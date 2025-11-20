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
    public class RendimientoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RendimientoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rendimientoes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Rendimientos.Include(r => r.Estudiante).Include(r => r.Materia);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Rendimientoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Consulta para obtener todos los rendimientos asociados con el estudiante
            var rendimientos = await _context.Rendimientos
                .Include(r => r.Estudiante)    // Incluye los datos del estudiante
                .Include(r => r.Materia)       // Incluye los datos de la materia
                .Where(r => r.EstudianteId == id) // Filtra por el estudiante especificado
                .ToListAsync();

            if (!rendimientos.Any())
            {
                return NotFound();
            }

            return View(rendimientos);
        }


        // GET: Rendimientoes/Create
        public IActionResult Create()
        {
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos");
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre");
            return View();
        }

        // POST: Rendimientoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Fallas,MateriaId,EstudianteId,AjusteRazonable,DescripcionAjusteRazonable")] Rendimiento rendimiento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rendimiento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos", rendimiento.EstudianteId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", rendimiento.MateriaId);
            return View(rendimiento);
        }

        // GET: Rendimientoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rendimiento = await _context.Rendimientos.FindAsync(id);
            if (rendimiento == null)
            {
                return NotFound();
            }
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos", rendimiento.EstudianteId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", rendimiento.MateriaId);
            return View(rendimiento);
        }

        // POST: Rendimientoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Fallas,MateriaId,EstudianteId,AjusteRazonable,DescripcionAjusteRazonable")] Rendimiento rendimiento)
        {
            if (id != rendimiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rendimiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RendimientoExists(rendimiento.Id))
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
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Apellidos", rendimiento.EstudianteId);
            ViewData["MateriaId"] = new SelectList(_context.Materias, "Id", "Nombre", rendimiento.MateriaId);
            return View(rendimiento);
        }

        // GET: Rendimientoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rendimiento = await _context.Rendimientos
                .Include(r => r.Estudiante)
                .Include(r => r.Materia)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (rendimiento == null)
            {
                return NotFound();
            }

            return View(rendimiento);
        }

        // POST: Rendimientoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rendimiento = await _context.Rendimientos.FindAsync(id);
            if (rendimiento != null)
            {
                _context.Rendimientos.Remove(rendimiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Semaforo(int id)
        {
            // Consulta para obtener todos los rendimientos asociados con el estudiante
            var rendimientos = await _context.Rendimientos
                .Include(r => r.Materia)    // Incluye Materia para Intensidad Horaria
                .Include(r => r.Estudiante) // Incluye Estudiante para el Nombre
                .Where(r => r.EstudianteId == id) // Filtra por el estudiante especificado
                .ToListAsync();

            if (!rendimientos.Any())
            {
                return NotFound();
            }

            return View(rendimientos);
        }


        private bool RendimientoExists(int id)
        {
            return _context.Rendimientos.Any(e => e.Id == id);
        }

    }
}
