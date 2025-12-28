using System;
using FileManagement.Infrastructure.Persistence;
using FileManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

        using var context = new AppDbContext(optionsBuilder.Options);
        
        // Check if database exists and can be connected to
        try
        {
            Console.WriteLine("Checking database connection...");
            await context.Database.CanConnectAsync();
            Console.WriteLine("✓ Database connection successful");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Database connection failed: {ex.Message}");
            return;
        }

        // Check if admin user exists
        var adminEmail = "admin@filemanagement.com";
        var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);

        if (adminUser != null)
        {
            Console.WriteLine($"✓ Admin user found: {adminUser.Email}");
            Console.WriteLine($"User ID: {adminUser.Id}");
        }
        else
        {
            Console.WriteLine("✗ Admin user not found. You'll need to run the database seeder.");
            Console.WriteLine("Run this command in the FileManagement.API project directory:");
            Console.WriteLine("dotnet run --project ..\\FileManagement.API");
        }
    }
}
