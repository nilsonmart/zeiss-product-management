using Microsoft.EntityFrameworkCore;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.Infrastructure.Persistence;

public sealed class ProductDbContext : DbContext
{
    public const string ProductIdSequenceName = "ProductIdSequence";
    public const string ProductIdSequenceSchema = "dbo";

    public ProductDbContext(DbContextOptions<ProductDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>(ProductIdSequenceName, ProductIdSequenceSchema)
            .StartsAt(100000)
            .IncrementsBy(1)
            .HasMin(100000)
            .HasMax(999999)
            .IsCyclic(false);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
