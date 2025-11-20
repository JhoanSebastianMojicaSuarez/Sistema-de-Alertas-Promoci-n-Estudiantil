using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AppUdies.Data;
using AppUdies.Models;

namespace AppUdies.Controllers
{
    public class EstudianteForoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstudianteForoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EstudianteForoes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.EstudiantesForos.Include(e => e.Estudiante).Include(e => e.Foro);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: EstudianteForoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudianteForo = await _context.EstudiantesForos
                .Include(e => e.Estudiante)
                .Include(e => e.Foro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudianteForo == null)
            {
                return NotFound();
            }

            return View(estudianteForo);
        }

        // GET: EstudianteForoes/Create
        public IActionResult Create()
        {
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos");
            ViewData["ForoId"] = new SelectList(_context.Foros, "Id", "Asunto");
            return View();
        }

        // POST: EstudianteForoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EstudianteId,ForoId")] EstudianteForo estudianteForo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudianteForo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos", estudianteForo.EstudianteId);
            ViewData["ForoId"] = new SelectList(_context.Foros, "Id", "Asunto", estudianteForo.ForoId);
            return View(estudianteForo);
        }

        // GET: EstudianteForoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudianteForo = await _context.EstudiantesForos.FindAsync(id);
            if (estudianteForo == null)
            {
                return NotFound();
            }
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos", estudianteForo.EstudianteId);
            ViewData["ForoId"] = new SelectList(_context.Foros, "Id", "Asunto", estudianteForo.ForoId);
            return View(estudianteForo);
        }

        // POST: EstudianteForoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstudianteId,ForoId")] EstudianteForo estudianteForo)
        {
            if (id != estudianteForo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudianteForo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteForoExists(estudianteForo.Id))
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
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos", estudianteForo.EstudianteId);
            ViewData["ForoId"] = new SelectList(_context.Foros, "Id", "Asunto", estudianteForo.ForoId);
            return View(estudianteForo);
        }

        // GET: EstudianteForoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudianteForo = await _context.EstudiantesForos
                .Include(e => e.Estudiante)
                .Include(e => e.Foro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudianteForo == null)
            {
                return NotFound();
            }

            return View(estudianteForo);
        }

        // POST: EstudianteForoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudianteForo = await _context.EstudiantesForos.FindAsync(id);
            if (estudianteForo != null)
            {
                _context.EstudiantesForos.Remove(estudianteForo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstudianteForoExists(int id)
        {
            return _context.EstudiantesForos.Any(e => e.Id == id);
        }
    }
}
