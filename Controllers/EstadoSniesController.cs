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
    public class EstadoSniesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstadoSniesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EstadoSnies
        public async Task<IActionResult> Index()
        {
            return View(await _context.EstadoSnies.ToListAsync());
        }

        // GET: EstadoSnies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoSnies = await _context.EstadoSnies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estadoSnies == null)
            {
                return NotFound();
            }

            return View(estadoSnies);
        }

        // GET: EstadoSnies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EstadoSnies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre")] EstadoSnies estadoSnies)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estadoSnies);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(estadoSnies);
        }

        // GET: EstadoSnies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoSnies = await _context.EstadoSnies.FindAsync(id);
            if (estadoSnies == null)
            {
                return NotFound();
            }
            return View(estadoSnies);
        }

        // POST: EstadoSnies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre")] EstadoSnies estadoSnies)
        {
            if (id != estadoSnies.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estadoSnies);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstadoSniesExists(estadoSnies.Id))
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
            return View(estadoSnies);
        }

        // GET: EstadoSnies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoSnies = await _context.EstadoSnies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estadoSnies == null)
            {
                return NotFound();
            }

            return View(estadoSnies);
        }

        // POST: EstadoSnies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estadoSnies = await _context.EstadoSnies.FindAsync(id);
            if (estadoSnies != null)
            {
                _context.EstadoSnies.Remove(estadoSnies);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstadoSniesExists(int id)
        {
            return _context.EstadoSnies.Any(e => e.Id == id);
        }
    }
}
