using Backend.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Employee>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();

            // 1. Create Admin Role if not exists
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new Role
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    RoleName = "Admin",
                    RoleDescription = "Full access to the system",
                    DisplayName = "Administrator",
                    DefaultScreen = "/admin/dashboard",
                    Priority = 1,
                    IsShow = true
                });
            }

            // 2. Create the User if not exists
            var email = "luong@gmail.com";
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new Employee
                {
                    UserName = email,
                    Email = email,
                    FirstName = "Ngô",
                    MiddleName = "Anh",
                    LastName = "Lượng",
                    EmailConfirmed = true,
                    PhoneNumber = "0123456789",
                    JobTitle = "Administrator",
                    Gender = "Male",
                    Password = "123456",
                    Nationality = "Vietnamese",
                    AvatarUrl = "assets/images/default-avatar.png"
                };

                var createResult = await userManager.CreateAsync(user, "123456");
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
                else
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    Console.WriteLine($"Error seeding user: {errors}");
                }
            }
        }
    }
}
