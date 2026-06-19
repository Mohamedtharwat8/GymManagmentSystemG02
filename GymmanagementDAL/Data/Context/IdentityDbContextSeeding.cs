using GymmanagementDAL.Data.Entity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementDAL.Data.Context
{
    public static class IdentityDbContextSeeding
    {
        public static async Task SeedDataAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            // Seed Roles
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Seed Users
            if (!userManager.Users.Any())
            {
                var mainAdmin = new ApplicationUser()
                {
                    FirstName = "Marwan",
                    LastName = "Maher",
                    Email = "Marwan@gmail.com",
                    UserName = "MarwanMaher",
                    PhoneNumber = "01254879548",
                };

                var adminResult = await userManager.CreateAsync(mainAdmin, "P@ssw0rd123!");
                if (adminResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(mainAdmin, "SuperAdmin");
                }
                else
                {
                    foreach (var er in adminResult.Errors)
                        Console.WriteLine(er.Description);
                }

                var admin2 = new ApplicationUser()
                {
                    FirstName = "Ahmed",
                    LastName = "Magdy",
                    Email = "Ahmed@gmail.com",
                    UserName = "AhmedMagdy",
                    PhoneNumber = "01254879557",
                };

                var admin2Result = await userManager.CreateAsync(admin2, "P@ssw0rd123!");
                if (admin2Result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin2, "Admin");
                }
                else
                {
                    foreach (var er in admin2Result.Errors)
                        Console.WriteLine(er.Description);
                }
            }
        }
    }
}