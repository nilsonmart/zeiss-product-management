using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.Infrastructure.Persistence.Seed;

public static class ProductDbSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

        if (await context.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var products = new[]
        {
            Product.Create("ZEISS Progressive Individual 2", "Personalized progressive lens for daily use.", 499.90m, 25),
            Product.Create("ZEISS Single Vision ClearView", "High-precision single vision lens.", 189.50m, 40),
            Product.Create("ZEISS DriveSafe Lens", "Optimized lens for day and night driving.", 349.00m, 18),
            Product.Create("ZEISS BlueGuard Lens", "Blue light filtering lens for digital work.", 279.99m, 32),
            Product.Create("ZEISS PhotoFusion X", "Self-tinting lens with fast fade-back.", 399.00m, 15)
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync(cancellationToken);
    }
}
