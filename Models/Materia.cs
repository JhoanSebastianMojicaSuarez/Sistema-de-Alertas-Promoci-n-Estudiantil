
using System.ComponentModel.DataAnnotations;

namespace AppUdies.Models
{
    public class Materia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public int NumeroCreditos { get; set; }
        
        
        [Required]
        public int IntensidadHoraria { get; set; }

        //relaciones

        public List<Rendimiento> Rendimientos { get; set; }
    }
}
