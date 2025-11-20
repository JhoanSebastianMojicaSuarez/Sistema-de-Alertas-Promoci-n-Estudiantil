using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AppUdies.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [Display(Name = "Fecha Nacimiento")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        public List<Usuario> Usuarios { get; set; }
    }
}
