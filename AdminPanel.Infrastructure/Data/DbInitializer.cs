using AdminPanel.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AdminPanel.Infrastructure.Data;

public static class DbInitializer
{
    // 1. Your existing product seed method
    public static void Seed(ApplicationDbContext context)
    {
        if (context.Products.Any()) return; 

        var products = new List<Product>
        {
            new Product { Name = "Mechanical Keyboard", Description = "Cherry MX Red", Price = 99.99m, StockQuantity = 50, IsActive = true },
            new Product { Name = "Wireless Mouse", Description = "Ergonomic 2.4Ghz", Price = 45.00m, StockQuantity = 120, IsActive = true },
            new Product { Name = "27-inch Monitor", Description = "144Hz IPS Panel", Price = 250.00m, StockQuantity = 30, IsActive = true },
            new Product { Name = "USB-C Hub", Description = "7-in-1 adapter", Price = 29.99m, StockQuantity = 200, IsActive = true }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }

    // 2. NEW: The User Seed Method
    public static async Task SeedUserAsync(UserManager<IdentityUser> userManager)
    {
        var adminEmail = "admin@admin.com";

        // Check if the user already exists
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            // Create the new user
            var user = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true // Skips the "please verify your email" step
            };

            // Save them to the database with a strong password
            await userManager.CreateAsync(user, "Password123!");
        }
    }
}