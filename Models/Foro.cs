using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppUdies.Models
{
    public class Foro
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "El asunto no puede tener un largo mayor a 100.")]
        [Display(Name = "Asunto")]
        public string Asunto { get; set; }

        [Required]
        [Display(Name = "Fecha de creacion")]
        [DataType(DataType.Date)]
        public DateTime FechaCreacion { get; set; }

        [Required]
        [StringLength(254, ErrorMessage = "La descripcion no puede tener un largo mayor a 254.")]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }
        //relaciones
        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; }

        public virtual ICollection<EstudianteForo> EstudianteForo { get; set; }
    }
}
