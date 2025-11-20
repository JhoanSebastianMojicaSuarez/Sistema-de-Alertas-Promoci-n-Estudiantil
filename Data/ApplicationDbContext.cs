using AppUdies.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppUdies.Data
{
    public class ApplicationDbContext : IdentityDbContext <ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
      
        public DbSet<Foro> Foros { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Rendimiento> Rendimientos { get; set; }
        public DbSet<EstudianteForo> EstudiantesForos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Convenio> Convenios { get; set; }
        public DbSet<EstadoAcademico> EstadoAcademicos { get; set; }
        public DbSet<EstadoSnies> EstadoSnies { get; set; }

    }
}
