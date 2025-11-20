using AppUdies.Data.Static;
using AppUdies.Models;
using Microsoft.AspNetCore.Identity;

namespace AppUdies.Data
{
    public class AppDbInitializer
    {
        public static async Task SeedUserAndRolesAsync(IApplicationBuilder applicationBuilder)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateAsyncScope())
            {
                var services = serviceScope.ServiceProvider;
                var context = services.GetRequiredService<ApplicationDbContext>();

                //Roles
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                if (await roleManager.FindByNameAsync(UserRoles.Admin) == null)
                {
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
                }
                if (await roleManager.FindByNameAsync(UserRoles.User) == null)
                {
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.User));
                }

                string password = "Ab.123456789";
                string email = "jose@gmail.com";
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                //Administrador 1
                if (await userManager.FindByNameAsync(email) == null)
                {
                    var user = new ApplicationUser()
                    {
                        UserName = email,
                        FechaNacimiento = new DateTime(2000, 1, 1),
                        Email = email,
                        PhoneNumber = "+573015489951",
                        EmailConfirmed = true,
                    };
                    var result = await userManager.CreateAsync(user);
                    if (result.Succeeded)
                    {
                        await userManager.AddPasswordAsync(user, password);
                        await userManager.AddToRoleAsync(user, UserRoles.Admin);
                    }
                }

                //Administrador 2
                if (await userManager.FindByNameAsync("ana@gmail.com") == null)
                {
                    var user2 = new ApplicationUser()
                    {
                        UserName = "danielra1847@gmail.com",
                        FechaNacimiento = new DateTime(2002, 4, 28),
                        Email = "danielra1847@gmail.com",
                        PhoneNumber = "+573242904462",
                        EmailConfirmed = true,
                    };
                    var result2 = await userManager.CreateAsync(user2);
                    if (result2.Succeeded)
                    {
                        await userManager.AddPasswordAsync(user2, "Daniel.1234");
                        await userManager.AddToRoleAsync(user2, UserRoles.Admin);
                    }
                }
            }
        }
    }
}
