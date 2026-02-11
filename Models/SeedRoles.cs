using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseSystem.Models
{
    public static class SeedRoles
    {
        public static async Task CreateRoles(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                string[] roleNames = { "Admin", "Instructor", "Student" };

                foreach (var roleName in roleNames)
                {
                    var roleExist = await roleManager.RoleExistsAsync(roleName);
                    if (!roleExist)
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }

                // Створення адміністратора за замовчуванням (опційно)
                var adminUser = await userManager.FindByEmailAsync("admin@courses.com");
                if (adminUser == null)
                {
                    var admin = new ApplicationUser
                    {
                        UserName = "admin@courses.com",
                        Email = "admin@courses.com",
                        FirstName = "Admin",
                        LastName = "System",
                        EmailConfirmed = true
                    };

                    var createAdmin = await userManager.CreateAsync(admin, "Admin123!");
                    if (createAdmin.Succeeded)
                    {
                        await userManager.AddToRoleAsync(admin, "Admin");
                    }
                }
            }
        }
    }
}