using AppUdies.Data.Static;
using AppUdies.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppUdies.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = UserRoles.Admin)]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<List<object>> GetFallasPorEstudiante()
        {
            List<object> data = new List<object>();

            List<string> labels = await _context.Estudiantes
                .Select(e => e.Nombres)
                .ToListAsync();
            data.Add(labels);

            var fallasCounts = await _context.Rendimientos
                .GroupBy(r => r.EstudianteId)
                .Select(g => new { EstudianteId = g.Key, TotalFallas = g.Sum(r => r.Fallas) })
                .ToListAsync();

            List<int> fallasPorEstudiante = fallasCounts.Select(fc => fc.TotalFallas).ToList();
            data.Add(fallasPorEstudiante);

            return data;
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<List<object>> GetDistribucionPorEstadoAcademico()
        {
            List<object> data = new List<object>();

            List<string> labels = await _context.EstadoAcademicos
                .Select(e => e.Nombre)
                .ToListAsync();
            data.Add(labels);

            var estadoCounts = await _context.Estudiantes
                .GroupBy(e => e.EstadoAcademicoId)
                .Select(g => new { EstadoAcademicoId = g.Key, Count = g.Count() })
                .ToListAsync();

            List<int> estudiantesPorEstado = estadoCounts.Select(ec => ec.Count).ToList();
            data.Add(estudiantesPorEstado);

            return data;
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<List<object>> GetEstudiantesPorConvenio()
        {
            List<object> data = new List<object>();

            List<string> labels = await _context.Convenios
                .Select(c => c.Nombre)
                .ToListAsync();
            data.Add(labels);

            var convenioCounts = await _context.Estudiantes
                .GroupBy(e => e.ConvenioId)
                .Select(g => new { ConvenioId = g.Key, Count = g.Count() })
                .ToListAsync();

            List<int> estudiantesPorConvenio = convenioCounts.Select(cc => cc.Count).ToList();
            data.Add(estudiantesPorConvenio);

            return data;
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<List<object>> GetFallasPorMateria()
        {
            List<object> data = new List<object>();

            List<string> labels = await _context.Materias
                .Select(m => m.Nombre)
                .ToListAsync();
            data.Add(labels);

            var fallasCounts = await _context.Rendimientos
                .GroupBy(r => r.MateriaId)
                .Select(g => new { MateriaId = g.Key, TotalFallas = g.Sum(r => r.Fallas) })
                .ToListAsync();

            List<int> fallasPorMateria = fallasCounts.Select(fc => fc.TotalFallas).ToList();
            data.Add(fallasPorMateria);

            return data;
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<List<object>> GetIntensidadHorariaYCreditosPorMateria()
        {
            var data = await _context.Materias
                .Select(m => new
                {
                    Nombre = m.Nombre,
                    Creditos = m.NumeroCreditos,
                    IntensidadHoraria = m.IntensidadHoraria
                })
                .ToListAsync();

            List<object> formattedData = new List<object>();
            formattedData.Add(data.Select(d => d.Nombre).ToList());
            formattedData.Add(data.Select(d => d.Creditos).ToList());
            formattedData.Add(data.Select(d => d.IntensidadHoraria).ToList());

            return formattedData;
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<List<object>> GetEstudiantesPorEstadoSnies()
        {
            List<object> data = new List<object>();

            List<string> labels = await _context.EstadoSnies
                .Select(e => e.Nombre)
                .ToListAsync();
            data.Add(labels);

            var estadoSniesCounts = await _context.Estudiantes
                .GroupBy(e => e.EstadoSniesId)
                .Select(g => new { EstadoSniesId = g.Key, Count = g.Count() })
                .ToListAsync();

            List<int> estudiantesPorEstadoSnies = estadoSniesCounts.Select(esc => esc.Count).ToList();
            data.Add(estudiantesPorEstadoSnies);

            return data;
        }
    }
}
