using System.ComponentModel.DataAnnotations;

namespace AppUdies.Models
{
    public class EstadoAcademico
    {
        [Key]
        public int Id { get; set; }


        [Required]
        public string Nombre { get; set; }


        public List<Estudiante> Estudiante { get; set; }
    }
}
