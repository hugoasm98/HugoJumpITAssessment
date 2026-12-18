using HugoZeissAssessment.DbModels;
using Microsoft.EntityFrameworkCore;
using HugoZeissAssessment.DbModels.Tables;

namespace HugoZeissAssessment.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Product.AnyAsync())
            return;

        var products = new List<Product>
        {
            new(10, "Laptop"),
            new(25, "Keyboard"),
            new(50, "Mouse"),
            new(15, "Monitor"),
            new(30, "Headset")
        };

        await context.Product.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}