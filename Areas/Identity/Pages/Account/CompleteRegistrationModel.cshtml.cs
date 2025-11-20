using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AppUdies.Data;
using AppUdies.Models;

namespace AppUdies.Areas.Identity.Pages.Account
{
    public class CompleteRegistrationModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public CompleteRegistrationModel(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            public string Nombres { get; set; }

            [Required]
            public string Apellidos { get; set; }

            [Required]
            [DataType(DataType.Date)]
            public DateTime FechaNacimiento { get; set; }

            [Required]
            [Phone]
            [Display(Name = "Phone number")]
            public string PhoneNumber { get; set; }
        }

        public async Task<IActionResult> OnPostAsync(string userId)
        {
            if (userId == null)
            {
                Console.WriteLine("El usuario es: " + userId);
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{userId}'.");
            }
            user.FechaNacimiento = Input.FechaNacimiento;
            user.PhoneNumber = Input.PhoneNumber;
            // Crear Cliente
            var usuario = new Usuario
            {
                Nombres = Input.Nombres,
                Apellidos = Input.Apellidos,
                UserId = user.Id // Asignar la relación con ApplicationUser
            };
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}
