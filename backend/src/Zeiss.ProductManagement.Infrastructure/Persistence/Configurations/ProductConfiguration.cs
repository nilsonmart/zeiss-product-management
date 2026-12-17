using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Id)
            .ValueGeneratedOnAdd()
            .HasDefaultValueSql(
                $"NEXT VALUE FOR {ProductDbContext.ProductIdSequenceSchema}.{ProductDbContext.ProductIdSequenceName}");

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(Product.NameMaxLength);

        builder.Property(product => product.Description)
            .HasMaxLength(Product.DescriptionMaxLength);

        builder.Property(product => product.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(product => product.Stock)
            .IsRequired();

        builder.Property(product => product.CreatedAtUtc)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(product => product.UpdatedAtUtc)
            .HasColumnType("datetime2")
            .IsRequired();
    }
}
