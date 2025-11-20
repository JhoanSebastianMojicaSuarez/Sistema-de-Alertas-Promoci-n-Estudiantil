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
    public class EstudiantesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Estudiantes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Estudiantes.Include(e => e.Convenio).Include(e => e.EstadoAcademico).Include(e => e.EstadoSnies);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Estudiantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .Include(e => e.Convenio)
                .Include(e => e.EstadoAcademico)
                .Include(e => e.EstadoSnies)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // GET: Estudiantes/Create
        public IActionResult Create()
        {
            ViewData["ConvenioId"] = new SelectList(_context.Convenios, "Id", "Nombre");
            ViewData["EstadoAcademicoId"] = new SelectList(_context.EstadoAcademicos, "Id", "Nombre");
            ViewData["EstadoSniesId"] = new SelectList(_context.EstadoSnies, "Id", "Nombre");
            return View();
        }

        // POST: Estudiantes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombres,Apellidos,Semestre,Codigo,PeriodoAcademico,EstadoAcademicoId,EstadoSniesId,ConvenioId,Cedula")] Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ConvenioId"] = new SelectList(_context.Convenios, "Id", "Nombre", estudiante.ConvenioId);
            ViewData["EstadoAcademicoId"] = new SelectList(_context.EstadoAcademicos, "Id", "Nombre", estudiante.EstadoAcademicoId);
            ViewData["EstadoSniesId"] = new SelectList(_context.EstadoSnies, "Id", "Nombre", estudiante.EstadoSniesId);
            return View(estudiante);
        }

        // GET: Estudiantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            ViewData["ConvenioId"] = new SelectList(_context.Convenios, "Id", "Nombre", estudiante.ConvenioId);
            ViewData["EstadoAcademicoId"] = new SelectList(_context.EstadoAcademicos, "Id", "Nombre", estudiante.EstadoAcademicoId);
            ViewData["EstadoSniesId"] = new SelectList(_context.EstadoSnies, "Id", "Nombre", estudiante.EstadoSniesId);
            return View(estudiante);
        }

        // POST: Estudiantes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombres,Apellidos,Semestre,Codigo,PeriodoAcademico,EstadoAcademicoId,EstadoSniesId,ConvenioId,Cedula")] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExists(estudiante.Id))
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
            ViewData["ConvenioId"] = new SelectList(_context.Convenios, "Id", "Nombre", estudiante.ConvenioId);
            ViewData["EstadoAcademicoId"] = new SelectList(_context.EstadoAcademicos, "Id", "Nombre", estudiante.EstadoAcademicoId);
            ViewData["EstadoSniesId"] = new SelectList(_context.EstadoSnies, "Id", "Nombre", estudiante.EstadoSniesId);
            return View(estudiante);
        }

        // GET: Estudiantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .Include(e => e.Convenio)
                .Include(e => e.EstadoAcademico)
                .Include(e => e.EstadoSnies)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // POST: Estudiantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstudianteExists(int id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }

        public async Task<JsonResult> Buscar(string termino)
        {
            if (string.IsNullOrEmpty(termino))
            {
                return Json(new List<object>());
            }

            var estudiantes = await _context.Estudiantes
                .Include(e => e.EstadoAcademico)
                .Include(e => e.EstadoSnies)
                .Include(e => e.Convenio)
                .Where(e =>
                    e.Nombres.Contains(termino) ||
                    e.Apellidos.Contains(termino) ||
                    e.Codigo.Contains(termino) ||
                    e.Semestre.ToString().Contains(termino))
                .Select(e => new
                {
                    e.Id,
                    e.Nombres,
                    e.Apellidos,
                    e.Semestre,
                    e.Codigo,
                    e.PeriodoAcademico,
                    EstadoAcademico = e.EstadoAcademico != null ? e.EstadoAcademico.Nombre : "-",
                    EstadoSnies = e.EstadoSnies != null ? e.EstadoSnies.Nombre : "-",
                    Convenio = e.Convenio != null ? e.Convenio.Nombre : "-",
                    e.Cedula
                })
                .ToListAsync();

            return Json(estudiantes);
        }

    }
}