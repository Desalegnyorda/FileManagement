using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FileManagement.Core.Entities;
using FileManagement.Infrastructure.Persistence;
using System.Threading.Tasks;

namespace FileManagement.Infrastructure.Seeders;

public static class IdentitySeeder
{
    public static async Task SeedAsync(UserManager<User> userManager, AppDbContext context)
    {
        await context.Database.MigrateAsync();

        // Seed Groups if they don't exist
        var groups = new[]
        {
            new Group { Name = "AdminGroup", Description = "Administrators with full access" },
            new Group { Name = "HRGroup", Description = "Human Resources department" },
            new Group { Name = "EmployeeGroup", Description = "Regular employees" }
        };

        foreach (var group in groups)
        {
            if (!await context.Groups.AnyAsync(g => g.Name == group.Name))
            {
                await context.Groups.AddAsync(group);
            }
        }
        await context.SaveChangesAsync();

        // Seed Admin user if it doesn't exist
        const string adminEmail = "admin@filemanagement.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        var adminGroup = await context.Groups.FirstOrDefaultAsync(g => g.Name == "AdminGroup");

        if (adminUser == null && adminGroup != null)
        {
            adminUser = new User
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User"
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            
            if (result.Succeeded)
            {
                // Add user to AdminGroup
                await context.UserGroups.AddAsync(new UserGroup 
                { 
                    UserId = adminUser.Id, 
                    GroupId = adminGroup.Id 
                });
                await context.SaveChangesAsync();
            }
        }
        else if (adminUser != null && adminGroup != null && 
                !await context.UserGroups.AnyAsync(ug => ug.UserId == adminUser.Id && ug.GroupId == adminGroup.Id))
        {
            // Ensure admin is in AdminGroup
            await context.UserGroups.AddAsync(new UserGroup 
            { 
                UserId = adminUser.Id, 
                GroupId = adminGroup.Id 
            });
            await context.SaveChangesAsync();
        }
    }
}