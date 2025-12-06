using Microsoft.AspNetCore.Identity;
using SampleWebAppWithDB.Entities;

namespace SampleWebAppWithDB.Data
{
    public static class SeedRolesAndAdmin
    {
        public static async Task Create(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            // 1. Ensure Admin role exists
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            // 2. Create admin user
            string email = "admin@school.com";
            string password = "Admin123$";

            var admin = await userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FirstName = "System",
                    LastName = "Administrator"
                };

                await userManager.CreateAsync(admin, password);
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
