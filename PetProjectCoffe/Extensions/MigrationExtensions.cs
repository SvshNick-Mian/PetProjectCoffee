using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PetProjectCoffe.Extensions
{
    public static class MigrationExtensions
    {
        public static async Task ApplyMigrationsAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await dbContext.Database.MigrateAsync();
        }
        public static async Task SeedAdminAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            var adminEmail = config["Seed:AdminEmail"];
            var adminPassword = config["Seed:AdminPassword"];


            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            {
                if (app.Environment.IsDevelopment())
                {
                    adminEmail = "admin@coffe.local";
                    adminPassword = "Admin123!";
                }
                else
                {

                    return;
                }
            }

            var exists = await db.Users.AnyAsync(u => u.Email == adminEmail);
            if (exists) return;

            var passwordHash = hasher.Hash(adminPassword);

            
            var admin = new User("admin", adminEmail, passwordHash, Domain.Enums.Role.Admin);

            db.Users.Add(admin);

            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                
            }
        }
    }
}
