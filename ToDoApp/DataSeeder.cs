using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ToDoApp.Data;
using ToDoApp.Models.Entities;
using ToDoApp.Services;

public static class DataSeeder
{
    public static void SeedUsers(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaskToDoContext>();

        context.Database.Migrate(); // Apply any pending migrations

        // Seed roles first
        SeedRoles(context);

        // Seed admin user
        SeedAdminUser(context);
    }

    private static void SeedRoles(TaskToDoContext context)
    {
        if (!context.Roles.Any())
        {
            var roles = new[]
            {
                new Role { Name = "Admin" },
                new Role { Name = "User" }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }
    }

    private static void SeedAdminUser(TaskToDoContext context)
    {
        if (!context.UsersAccounts.Any(u => u.UserName == "admin"))
        {
            var adminUser = new UserAccount
            {
                FullName = "Administrator",
                UserName = "admin",
                Password = PasswordHashHandler.HashPassword("admin123")
            };

            context.UsersAccounts.Add(adminUser);
            context.SaveChanges();

            // Assign Admin role to the admin user
            var adminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin");
            if (adminRole != null)
            {
                var userRole = new UserRole
                {
                    UserAccountId = adminUser.Id,
                    RoleId = adminRole.Id
                };

                context.UserRoles.Add(userRole);
                context.SaveChanges();
            }
        }
        else
        {
            // Check if existing admin user has admin role
            var existingAdmin = context.UsersAccounts.FirstOrDefault(u => u.UserName == "admin");
            var adminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin");

            if (existingAdmin != null && adminRole != null)
            {
                var hasAdminRole = context.UserRoles.Any(ur =>
                    ur.UserAccountId == existingAdmin.Id && ur.RoleId == adminRole.Id);

                if (!hasAdminRole)
                {
                    var userRole = new UserRole
                    {
                        UserAccountId = existingAdmin.Id,
                        RoleId = adminRole.Id
                    };

                    context.UserRoles.Add(userRole);
                    context.SaveChanges();
                }
            }
        }
    }
}
