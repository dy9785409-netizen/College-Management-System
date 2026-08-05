using CollegeManagementSystem.Data;
using CollegeManagementSystem.Enums;
using CollegeManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementSystem.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<User>>();


            // Create Admin Role
            var adminRole = await context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "Admin");


            if (adminRole == null)
            {
                adminRole = new Role
                {
                    RoleName = "Admin"
                };

                context.Roles.Add(adminRole);

                await context.SaveChangesAsync();
            }



            // Create Admin User
            var adminUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "admin@gmail.com");


            if (adminUser == null)
            {
                adminUser = new User
                {
                    FullName = "Admin",
                    Email = "admin@gmail.com",
                    Mobile = "0000000000",
                    RoleId = adminRole.RoleId,
                    Status = UserStatus.Active
                };


                adminUser.PasswordHash =
                    passwordHasher.HashPassword(
                        adminUser,
                        "Admin@123"
                    );


                context.Users.Add(adminUser);

                await context.SaveChangesAsync();
            }



            // Create Dinesh User
            var dineshUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "Dinesh010@gmail.com");


            if (dineshUser == null)
            {
                dineshUser = new User
                {
                    FullName = "Dinesh",
                    Email = "Dinesh010@gmail.com",
                    Mobile = "0000000000",
                    RoleId = adminRole.RoleId,
                    Status = UserStatus.Active
                };


                dineshUser.PasswordHash =
                    passwordHasher.HashPassword(
                        dineshUser,
                        "Dky@0000"
                    );


                context.Users.Add(dineshUser);

                await context.SaveChangesAsync();
            }
        }
    }
}