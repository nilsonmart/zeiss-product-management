using System.Reflection;
using Zeiss.ProductManagement.Domain.Entities;
using Zeiss.ProductManagement.Domain.Exceptions;

namespace Zeiss.ProductManagement.UnitTests;

public class ProductTests
{
    private const int ExistingId = 42;

    public class Create
    {
        [Fact]
        public void WithValidData_SetsNormalizedInitialStateAndTimestamps()
        {
            var before = DateTime.UtcNow;

            var product = Product.Create("  Progressive Lens  ", "  Daily use  ", 199.90m, 10);

            var after = DateTime.UtcNow;

            Assert.Equal(0, product.Id);
            Assert.Equal("Progressive Lens", product.Name);
            Assert.Equal("Daily use", product.Description);
            Assert.Equal(199.90m, product.Price);
            Assert.Equal(10, product.Stock);
            Assert.Equal(DateTimeKind.Utc, product.CreatedAtUtc.Kind);
            Assert.Equal(DateTimeKind.Utc, product.UpdatedAtUtc.Kind);
            Assert.InRange(product.CreatedAtUtc, before, after);
            Assert.Equal(product.CreatedAtUtc, product.UpdatedAtUtc);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\r\n")]
        public void WhenNameIsNullOrWhiteSpace_ThrowsDomainValidationException(string? name)
        {
            var exception = Assert.Throws<DomainValidationException>(() =>
                Product.Create(name!, "Daily use", 10m, 1));

            Assert.Equal("Name is required.", exception.Message);
        }

        [Fact]
        public void WhenNameIsWhitespaceLongerThanMaxLength_ThrowsNameRequired()
        {
            var name = new string(' ', Product.NameMaxLength + 10);

            var exception = Assert.Throws<DomainValidationException>(() =>
                Product.Create(name, null, 1m, 0));

            Assert.Equal("Name is required.", exception.Message);
        }

        [Fact]
        public void WhenNameIsAtMaxLength_Succeeds()
        {
            var name = new string('n', Product.NameMaxLength);

            var product = Product.Create($"  {name}  ", null, 1m, 0);

            Assert.Equal(name, product.Name);
            Assert.Null(product.Description);
        }

        [Fact]
        public void WhenNameExceedsMaxLength_ThrowsDomainValidationException()
        {
            var name = $"  {new string('n', Product.NameMaxLength + 1)}  ";

            var exception = Assert.Throws<DomainValidationException>(() =>
                Product.Create(name, null, 1m, 0));

            Assert.Equal($"Name cannot exceed {Product.NameMaxLength} characters.", exception.Message);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("", null)]
        [InlineData("   ", null)]
        [InlineData("\t", null)]
        [InlineData("  Daily use  ", "Daily use")]
        public void WhenDescriptionIsNullWhiteSpaceOrPadded_NormalizesDescription(string? description, string? expected)
        {
            var product = Product.Create("Lens", description, 1m, 0);

            Assert.Equal(expected, product.Description);
        }

        [Fact]
        public void WhenDescriptionIsWhitespaceLongerThanMaxLength_StoresNull()
        {
            var description = new string(' ', Product.DescriptionMaxLength + 10);

            var product = Product.Create("Lens", description, 1m, 0);

            Assert.Null(product.Description);
        }

        [Fact]
        public void WhenDescriptionIsAtMaxLength_Succeeds()
        {
            var description = new string('d', Product.DescriptionMaxLength);

            var product = Product.Create("Lens", $"  {description}  ", 1m, 0);

            Assert.Equal(description, product.Description);
        }

        [Fact]
        public void WhenDescriptionExceedsMaxLength_ThrowsDomainValidationException()
        {
            var description = $"  {new string('d', Product.DescriptionMaxLength + 1)}  ";

            var exception = Assert.Throws<DomainValidationException>(() =>
                Product.Create("Lens", description, 1m, 0));

            Assert.Equal(
                $"Description cannot exceed {Product.DescriptionMaxLength} characters.",
                exception.Message);
        }

        [Fact]
        public void WhenPriceIsSmallestPositiveValue_Succeeds()
        {
            var product = Product.Create("Lens", null, 0.01m, 0);

            Assert.Equal(0.01m, product.Price);
            Assert.Equal(0, product.Stock);
        }

        [Theory]
        [MemberData(nameof(NonPositivePrices), MemberType = typeof(ProductTests))]
        public void WhenPriceIsZeroOrNegative_ThrowsDomainValidationException(decimal price)
        {
            var exception = Assert.Throws<DomainValidationException>(() =>
                Product.Create("Lens", null, price, 1));

            Assert.Equal("Price must be greater than zero.", exception.Message);
        }

        [Fact]
        public void WhenStockIsZero_Succeeds()
        {
            var product = Product.Create("Lens", null, 1m, 0);

            Assert.Equal(0, product.Stock);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-10)]
        [InlineData(int.MinValue)]
        public void WhenStockIsNegative_ThrowsDomainValidationException(int stock)
        {
            var exception = Assert.Throws<DomainValidationException>(() =>
                Product.Create("Lens", null, 1m, stock));

            Assert.Equal("Stock cannot be negative.", exception.Message);
        }
    }

    public class UpdateDetails
    {
        [Fact]
        public void WithValidData_UpdatesNameDescriptionAndPrice()
        {
            var product = CreateProduct();

            product.UpdateDetails("  Updated Lens  ", "  Updated description  ", 250.50m);

            Assert.Equal("Updated Lens", product.Name);
            Assert.Equal("Updated description", product.Description);
            Assert.Equal(250.50m, product.Price);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("", null)]
        [InlineData("   ", null)]
        [InlineData("\t", null)]
        [InlineData("  Daily wear  ", "Daily wear")]
        public void WithDescription_NormalizesDescription(string? description, string? expected)
        {
            var product = CreateProduct();

            product.UpdateDetails("  Lens  ", description, 20m);

            Assert.Equal("Lens", product.Name);
            Assert.Equal(expected, product.Description);
            Assert.Equal(20m, product.Price);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        [InlineData("\t")]
        [InlineData("\r\n")]
        public void WhenNameIsNullOrWhiteSpace_ThrowsAndLeavesProductUnchanged(string? name)
        {
            var product = CreateProduct();
            var before = ProductState.Capture(product);

            var exception = Assert.Throws<DomainValidationException>(() =>
                product.UpdateDetails(name!, "Replacement", 50m));

            Assert.Equal("Name is required.", exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
        }

        [Fact]
        public void WhenNameExceedsMaxLength_ThrowsAndLeavesProductUnchanged()
        {
            var product = CreateProduct();
            var before = ProductState.Capture(product);
            var name = new string('n', Product.NameMaxLength + 1);

            var exception = Assert.Throws<DomainValidationException>(() =>
                product.UpdateDetails(name, "Replacement", 50m));

            Assert.Equal($"Name cannot exceed {Product.NameMaxLength} characters.", exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
        }

        [Fact]
        public void WhenDescriptionExceedsMaxLength_ThrowsAndLeavesPriceAndTimestampUnchanged()
        {
            var product = CreateProduct();
            var before = ProductState.Capture(product);
            var description = new string('d', Product.DescriptionMaxLength + 1);

            var exception = Assert.Throws<DomainValidationException>(() =>
                product.UpdateDetails(product.Name, description, 50m));

            Assert.Equal(
                $"Description cannot exceed {Product.DescriptionMaxLength} characters.",
                exception.Message);
            Assert.Equal(before.Name, product.Name);
            Assert.Equal(before.Description, product.Description);
            Assert.Equal(before.Price, product.Price);
            Assert.Equal(before.Stock, product.Stock);
            Assert.Equal(before.Id, product.Id);
            Assert.Equal(before.CreatedAtUtc, product.CreatedAtUtc);
            Assert.Equal(before.UpdatedAtUtc, product.UpdatedAtUtc);
        }

        [Theory]
        [MemberData(nameof(NonPositivePrices), MemberType = typeof(ProductTests))]
        public void WhenPriceIsZeroOrNegative_ThrowsAndLeavesProductUnchanged(decimal price)
        {
            var product = CreateProduct();
            var before = ProductState.Capture(product);

            var exception = Assert.Throws<DomainValidationException>(() =>
                product.UpdateDetails(before.Name, before.Description, price));

            Assert.Equal("Price must be greater than zero.", exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
        }

        [Fact]
        public void DoesNotChangeStock()
        {
            const int stock = 10;
            var product = CreateProduct(stock: stock);

            product.UpdateDetails("Updated Lens", "Updated description", 250m);

            Assert.Equal(stock, product.Stock);
        }

        [Fact]
        public void DoesNotChangeId()
        {
            const int id = 42;
            var product = CreateProduct(id: id);

            product.UpdateDetails("Updated Lens", "Updated description", 250m);

            Assert.Equal(id, product.Id);
        }

        [Fact]
        public void RefreshesUpdatedAtUtcWithoutChangingCreatedAtUtc()
        {
            var product = CreateProduct();
            var createdAt = product.CreatedAtUtc;
            var previousUpdatedAt = product.UpdatedAtUtc;

            WaitUntilUtcNowIsAfter(previousUpdatedAt);

            var before = DateTime.UtcNow;
            product.UpdateDetails("Updated Lens", "Updated description", 250m);
            var after = DateTime.UtcNow;

            Assert.Equal(createdAt, product.CreatedAtUtc);
            Assert.Equal(DateTimeKind.Utc, product.UpdatedAtUtc.Kind);
            Assert.InRange(product.UpdatedAtUtc, before, after);
            Assert.True(product.UpdatedAtUtc > previousUpdatedAt);
        }
    }

    public class DecreaseStock
    {
        [Theory]
        [InlineData(10, 1, 9)]
        [InlineData(10, 10, 0)]
        [InlineData(1, 1, 0)]
        public void WithValidQuantity_ReducesStockAndKeepsItNonNegative(int initialStock, int quantity, int expectedStock)
        {
            var product = CreateProduct(stock: initialStock);
            var id = product.Id;

            product.DecreaseStock(quantity);

            Assert.Equal(expectedStock, product.Stock);
            Assert.InRange(product.Stock, 0, initialStock);
            Assert.Equal(id, product.Id);
        }

        [Fact]
        public void WithValidQuantity_RefreshesUpdatedAtUtcWithoutChangingCreatedAtUtc()
        {
            var product = CreateProduct(stock: 10);
            var createdAt = product.CreatedAtUtc;
            var previousUpdatedAt = product.UpdatedAtUtc;

            WaitUntilUtcNowIsAfter(previousUpdatedAt);

            var before = DateTime.UtcNow;
            product.DecreaseStock(4);
            var after = DateTime.UtcNow;

            Assert.Equal(6, product.Stock);
            Assert.Equal(createdAt, product.CreatedAtUtc);
            Assert.Equal(DateTimeKind.Utc, product.UpdatedAtUtc.Kind);
            Assert.InRange(product.UpdatedAtUtc, before, after);
            Assert.True(product.UpdatedAtUtc > previousUpdatedAt);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void WhenQuantityIsZeroOrNegative_ThrowsAndLeavesProductUnchanged(int quantity)
        {
            var product = CreateProduct(stock: 5);
            var before = ProductState.Capture(product);

            var exception = Assert.Throws<DomainValidationException>(() => product.DecreaseStock(quantity));

            Assert.Equal("Quantity must be greater than zero.", exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
            Assert.True(product.Stock >= 0);
        }

        [Theory]
        [InlineData(5, 6)]
        [InlineData(0, 1)]
        [InlineData(1, int.MaxValue)]
        public void WhenQuantityExceedsStock_ThrowsInsufficientStockExceptionAndDoesNotMakeStockNegative(
            int initialStock,
            int quantity)
        {
            var product = CreateProduct(stock: initialStock);
            var before = ProductState.Capture(product);

            var exception = Assert.Throws<InsufficientStockException>(() => product.DecreaseStock(quantity));

            Assert.IsAssignableFrom<DomainException>(exception);
            Assert.Equal(initialStock, exception.AvailableStock);
            Assert.Equal(quantity, exception.RequestedQuantity);
            Assert.Equal(
                $"Insufficient stock. Available: {initialStock}, requested: {quantity}.",
                exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
            Assert.Equal(initialStock, product.Stock);
            Assert.InRange(product.Stock, 0, initialStock);
        }
    }

    public class AddStock
    {
        [Theory]
        [InlineData(0, 1, 1)]
        [InlineData(10, 5, 15)]
        [InlineData(0, int.MaxValue, int.MaxValue)]
        [InlineData(int.MaxValue - 5, 5, int.MaxValue)]
        public void WithValidQuantity_IncreasesStock(int initialStock, int quantity, int expectedStock)
        {
            var product = CreateProduct(stock: initialStock);
            var id = product.Id;

            product.AddStock(quantity);

            Assert.Equal(expectedStock, product.Stock);
            Assert.Equal(id, product.Id);
        }

        [Fact]
        public void WithValidQuantity_RefreshesUpdatedAtUtcWithoutChangingCreatedAtUtc()
        {
            var product = CreateProduct(stock: 10);
            var createdAt = product.CreatedAtUtc;
            var previousUpdatedAt = product.UpdatedAtUtc;

            WaitUntilUtcNowIsAfter(previousUpdatedAt);

            var before = DateTime.UtcNow;
            product.AddStock(4);
            var after = DateTime.UtcNow;

            Assert.Equal(14, product.Stock);
            Assert.Equal(createdAt, product.CreatedAtUtc);
            Assert.Equal(DateTimeKind.Utc, product.UpdatedAtUtc.Kind);
            Assert.InRange(product.UpdatedAtUtc, before, after);
            Assert.True(product.UpdatedAtUtc > previousUpdatedAt);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void WhenQuantityIsZeroOrNegative_ThrowsAndLeavesProductUnchanged(int quantity)
        {
            var product = CreateProduct(stock: 5);
            var before = ProductState.Capture(product);

            var exception = Assert.Throws<DomainValidationException>(() => product.AddStock(quantity));

            Assert.Equal("Quantity must be greater than zero.", exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
        }

        [Theory]
        [InlineData(int.MaxValue, 1)]
        [InlineData(int.MaxValue - 4, 5)]
        [InlineData(1, int.MaxValue)]
        public void WhenQuantityWouldOverflow_ThrowsAndLeavesProductUnchanged(int initialStock, int quantity)
        {
            var product = CreateProduct(stock: initialStock);
            var before = ProductState.Capture(product);

            var exception = Assert.Throws<DomainValidationException>(() => product.AddStock(quantity));

            Assert.Equal("Adding the requested quantity would overflow stock.", exception.Message);
            Assert.Equal(before, ProductState.Capture(product));
            Assert.Equal(initialStock, product.Stock);
        }
    }

    public static TheoryData<decimal> NonPositivePrices { get; } = new()
    {
        0m,
        -0.01m,
        -1m,
        decimal.MinValue
    };

    private static Product CreateProduct(
        string name = "Progressive Lens",
        string? description = "Daily use",
        decimal price = 199.90m,
        int stock = 10,
        int? id = ExistingId)
    {
        var product = Product.Create(name, description, price, stock);

        if (id is not null)
        {
            AssignId(product, id.Value);
        }

        return product;
    }

    private static void AssignId(Product product, int id)
    {
        var property = typeof(Product).GetProperty(nameof(Product.Id))
            ?? throw new InvalidOperationException("Product.Id was not found.");

        var setter = property.GetSetMethod(nonPublic: true)
            ?? throw new InvalidOperationException("Product.Id setter was not found.");

        setter.Invoke(product, [id]);
    }

    private static void WaitUntilUtcNowIsAfter(DateTime timestamp)
    {
        var deadline = DateTime.UtcNow.AddSeconds(2);

        while (DateTime.UtcNow <= timestamp)
        {
            if (DateTime.UtcNow >= deadline)
            {
                throw new TimeoutException("The system clock did not advance in time.");
            }

            Thread.Sleep(1);
        }
    }

    private sealed record ProductState(
        int Id,
        string Name,
        string? Description,
        decimal Price,
        int Stock,
        DateTime CreatedAtUtc,
        DateTime UpdatedAtUtc)
    {
        public static ProductState Capture(Product product) =>
            new(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.Stock,
                product.CreatedAtUtc,
                product.UpdatedAtUtc);
    }
}
