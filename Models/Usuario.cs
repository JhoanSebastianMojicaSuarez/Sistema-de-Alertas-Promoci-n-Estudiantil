using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppUdies.Models
{
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "El nombre no puede tener un largo mayor a 50.")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "El apellido no puede tener un largo mayor a 50.")]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; }

        //relaciones
        public List<Foro> Foros { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser ApplicationUser { get; set; }
    }
}
