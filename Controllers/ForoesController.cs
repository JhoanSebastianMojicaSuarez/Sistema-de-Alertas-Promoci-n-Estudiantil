using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AppUdies.Data;
using AppUdies.Models;
using AppUdies.Data.Static;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Net.Sockets;


namespace AppUdies.Controllers
{
    public class ForoesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ForoesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Foroes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Foros.Include(f => f.Usuario);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Foroes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var foro = await _context.Foros
                .Include(f => f.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (foro == null)
            {
                return NotFound();
            }

            return View(foro);
        }

        // GET: Foroes/Create
        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Nombres");
            return View();
        }

        // POST: Foroes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Create([Bind("Id,Asunto,Descripcion,UsuarioId")] Foro foro)
        {
            if (ModelState.IsValid)
            {
                foro.FechaCreacion = DateTime.Now;
                _context.Add(foro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Apellidos", foro.UsuarioId);
            return View(foro);
        }

        // GET: Foroes/Edit/5
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var foro = await _context.Foros.FindAsync(id);
            if (foro == null)
            {
                return NotFound();
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Apellidos", foro.UsuarioId);
            return View(foro);
        }

        // POST: Foroes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Asunto,FechaCreacion,Descripcion,UsuarioId")] Foro foro)
        {
            if (id != foro.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(foro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ForoExists(foro.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Apellidos", foro.UsuarioId);
            return View(foro);
        }

        // GET: Foroes/Delete/5
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var foro = await _context.Foros
                .Include(f => f.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (foro == null)
            {
                return NotFound();
            }

            return View(foro);
        }

        // POST: Foroes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var foro = await _context.Foros.FindAsync(id);
            if (foro != null)
            {
                _context.Foros.Remove(foro);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //index usuario
        [Authorize]
        public async Task<IActionResult> IndexUser()
        {
            var userId = _userManager.GetUserId(User);
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(c => c.UserId == userId);

            if (usuario == null)
            {
                return NotFound();
            }

            var foros = await _context.Foros
                .Where(t => t.UsuarioId == usuario.Id)
                .ToListAsync();

            return View(foros);
        }

        // metodo crear para usuario Get
        [Authorize]
        public IActionResult CreateUser()
        {
            var userId = _userManager.GetUserId(User);
            var usuario = _context.Usuarios.FirstOrDefault(c => c.UserId == userId);

           // var EstudianteForo = _context.EstudiantesForos.FirstOrDefault(e => e.Id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View();
        }

        // metodo crear para usuario Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> CreateUser([Bind("Asunto,Descripcion")] Foro foro)
        {
            var userId = _userManager.GetUserId(User);
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(c => c.UserId == userId);

            if (usuario == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                foro.UsuarioId = usuario.Id;
                foro.FechaCreacion = DateTime.Now;
                _context.Add(foro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(IndexUser));
            }

            return View(foro);
        }
        // metodo editar para usuario Get
        [Authorize]
        public async Task<IActionResult> EditUser(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var cliente = await _context.Usuarios.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cliente == null)
            {
                return NotFound();
            }

            var foro = await _context.Foros.FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == cliente.Id);

            if (foro == null)
            {
                return NotFound();
            }


            return View(foro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> EditUser(int id, [Bind("Id,Asunto,Descripcion")] Foro ticket)
        {
            var userId = _userManager.GetUserId(User);
            var cliente = await _context.Usuarios.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cliente == null)
                return NotFound();

            if (id != ticket.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                   
                    var foroExistente = await _context.Foros
                        .FirstOrDefaultAsync(f => f.Id == id && f.UsuarioId == cliente.Id);

                    if (foroExistente == null)
                        return NotFound();

                    foroExistente.Asunto = ticket.Asunto;
                    foroExistente.Descripcion = ticket.Descripcion;

                    
                    foroExistente.FechaCreacion = foroExistente.FechaCreacion;
                    foroExistente.UsuarioId = cliente.Id;

                  
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ForoExists(ticket.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(IndexUser));
            }

            return View(ticket);
        }



        private bool ForoExists(int id)
        {
            return _context.Foros.Any(e => e.Id == id);
        }
    }
}
