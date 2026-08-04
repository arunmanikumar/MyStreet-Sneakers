using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using MyStreet.Domain.Entities;

namespace MyStreet.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();


        if (!await context.Users.AnyAsync())
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@mystreet.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                IsAdmin = true,
                CreatedAt = DateTime.UtcNow
            };


            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Normal",
                LastName = "User",
                Email = "user@mystreet.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                IsAdmin = false,
                CreatedAt = DateTime.UtcNow
            };


            await context.Users.AddRangeAsync(admin, user);
        }


        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Nike Air Max 270",
                    Brand = "Nike",
                    Description = "Comfortable everyday running sneaker",
                    Price = 150,
                    ImageUrl = "https://example.com/nike-airmax.jpg",
                    SizesCsv = "7,8,9,10",
                    StockQty = 25,
                    CreatedAt = DateTime.UtcNow
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Adidas Ultraboost",
                    Brand = "Adidas",
                    Description = "Premium running sneaker",
                    Price = 180,
                    ImageUrl = "https://example.com/adidas-ultra.jpg",
                    SizesCsv = "8,9,10,11",
                    StockQty = 15,
                    CreatedAt = DateTime.UtcNow
                },

                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "New Balance 550",
                    Brand = "New Balance",
                    Description = "Classic lifestyle sneaker",
                    Price = 120,
                    ImageUrl = "https://example.com/nb550.jpg",
                    SizesCsv = "7,8,9,10",
                    StockQty = 30,
                    CreatedAt = DateTime.UtcNow
                }
            };


            await context.Products.AddRangeAsync(products);
        }

        Console.WriteLine("MyStreet seed data executing...");
        await context.SaveChangesAsync();
        Console.WriteLine("MyStreet seed data completed...");
    }
}