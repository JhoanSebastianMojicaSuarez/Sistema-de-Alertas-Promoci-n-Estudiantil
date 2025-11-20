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
    public class EstadoAcademicoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstadoAcademicoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EstadoAcademicoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.EstadoAcademicos.ToListAsync());
        }

        // GET: EstadoAcademicoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoAcademico = await _context.EstadoAcademicos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estadoAcademico == null)
            {
                return NotFound();
            }

            return View(estadoAcademico);
        }

        // GET: EstadoAcademicoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EstadoAcademicoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre")] EstadoAcademico estadoAcademico)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estadoAcademico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(estadoAcademico);
        }

        // GET: EstadoAcademicoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoAcademico = await _context.EstadoAcademicos.FindAsync(id);
            if (estadoAcademico == null)
            {
                return NotFound();
            }
            return View(estadoAcademico);
        }

        // POST: EstadoAcademicoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre")] EstadoAcademico estadoAcademico)
        {
            if (id != estadoAcademico.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estadoAcademico);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstadoAcademicoExists(estadoAcademico.Id))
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
            return View(estadoAcademico);
        }

        // GET: EstadoAcademicoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoAcademico = await _context.EstadoAcademicos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estadoAcademico == null)
            {
                return NotFound();
            }

            return View(estadoAcademico);
        }

        // POST: EstadoAcademicoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estadoAcademico = await _context.EstadoAcademicos.FindAsync(id);
            if (estadoAcademico != null)
            {
                _context.EstadoAcademicos.Remove(estadoAcademico);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstadoAcademicoExists(int id)
        {
            return _context.EstadoAcademicos.Any(e => e.Id == id);
        }
    }
}
