using Zeiss.ProductManagement.Domain.Exceptions;

namespace Zeiss.ProductManagement.Domain.Entities;

public sealed class Product
{
    public const int NameMaxLength = 150;
    public const int DescriptionMaxLength = 500;

    public int Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private Product()
    {
    }

    private Product(string name, string? description, decimal price, int stock, DateTime utcNow)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CreatedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public static Product Create(string name, string? description, decimal price, int stock)
    {
        var normalizedName = ValidateName(name);
        var normalizedDescription = ValidateDescription(description);
        ValidatePrice(price);
        ValidateStock(stock);

        return new Product(normalizedName, normalizedDescription, price, stock, DateTime.UtcNow);
    }

    public void UpdateDetails(string name, string? description, decimal price)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        ValidatePrice(price);
        Price = price;
        Touch();
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainValidationException("Quantity must be greater than zero.");
        }

        if (quantity > Stock)
        {
            throw new InsufficientStockException(Stock, quantity);
        }

        Stock -= quantity;
        Touch();
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainValidationException("Quantity must be greater than zero.");
        }

        if (Stock > int.MaxValue - quantity)
        {
            throw new DomainValidationException("Adding the requested quantity would overflow stock.");
        }

        Stock += quantity;
        Touch();
    }

    private void Touch()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("Name is required.");
        }

        var normalized = name.Trim();

        if (normalized.Length > NameMaxLength)
        {
            throw new DomainValidationException($"Name cannot exceed {NameMaxLength} characters.");
        }

        return normalized;
    }

    private static string? ValidateDescription(string? description)
    {
        if (description is null)
        {
            return null;
        }

        var normalized = description.Trim();

        if (normalized.Length == 0)
        {
            return null;
        }

        if (normalized.Length > DescriptionMaxLength)
        {
            throw new DomainValidationException($"Description cannot exceed {DescriptionMaxLength} characters.");
        }

        return normalized;
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new DomainValidationException("Price must be greater than zero.");
        }
    }

    private static void ValidateStock(int stock)
    {
        if (stock < 0)
        {
            throw new DomainValidationException("Stock cannot be negative.");
        }
    }
}
