using Humanizer.Localisation.DateToOrdinalWords;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppUdies.Models
{
    public class Estudiante
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "El nombre no puede tener un largo mayor a 50.")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "El apellido no puede tener un largo mayor a 50.")]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; }

        [Required]
        public int Semestre { get; set; }

        [Required]
        public string Codigo { get; set; }

        [Required]

        public string PeriodoAcademico { get; set; }
        //relaciones
        public int EstadoAcademicoId { get; set; }
        [ForeignKey("EstadoAcademicoId")]
        public EstadoAcademico EstadoAcademico { get; set; }

        public int EstadoSniesId { get; set; }
        [ForeignKey("EstadoSniesId")]
        public EstadoSnies EstadoSnies { get; set; }

        public int ConvenioId {  get; set; }
        [ForeignKey("ConvenioId")]
        public Convenio Convenio { get; set; }
        public string? Cedula { get; set; }

        public virtual ICollection<EstudianteForo> EstudianteForo { get; set; }


    }
}
