using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace HealingShelter.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            // Get User and Role managers from the service container
            var userManager = service.GetService<UserManager<IdentityUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();

            // 1. Create Roles (Admin and User)
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            
            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));

            // 2. Create the Admin User
            var adminEmail = "admin@shelter.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                // Create the user with a specific password
                var result = await userManager.CreateAsync(newAdmin, "Admin1234!");

                if (result.Succeeded)
                {
                    // Assign the Admin role to this user
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}