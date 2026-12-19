using Zeiss.ProductManagement.Application.Common;
using Zeiss.ProductManagement.Application.DTOs.Products;
using Zeiss.ProductManagement.Application.Services;
using Zeiss.ProductManagement.Domain.Entities;
using Zeiss.ProductManagement.Domain.Exceptions;
using Zeiss.ProductManagement.TestUtilities.Fakes;

namespace Zeiss.ProductManagement.UnitTests;

public class ProductServiceTests
{
    public class GetAll
    {
        [Fact]
        public async Task ReturnsMappedProductsOrderedById()
        {
            var repository = new InMemoryProductRepository();
            var service = new ProductService(repository);

            await service.CreateAsync(new CreateProductRequest
            {
                Name = "Lens A",
                Description = "A",
                Price = 10m,
                Stock = 1
            });
            await service.CreateAsync(new CreateProductRequest
            {
                Name = "Lens B",
                Description = "B",
                Price = 20m,
                Stock = 2
            });

            var products = await service.GetAllAsync();

            Assert.Equal(2, products.Count);
            Assert.Equal(1, products[0].Id);
            Assert.Equal("Lens A", products[0].Name);
            Assert.Equal(2, products[1].Id);
            Assert.Equal("Lens B", products[1].Name);
        }

        [Fact]
        public async Task WhenEmpty_ReturnsEmptyList()
        {
            var service = CreateService();

            var products = await service.GetAllAsync();

            Assert.Empty(products);
        }
    }

    public class GetById
    {
        [Fact]
        public async Task WhenProductExists_ReturnsSuccessWithDto()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest());

            var result = await service.GetByIdAsync(created.Id);

            Assert.Equal(ProductOperationStatus.Success, result.Status);
            Assert.NotNull(result.Product);
            Assert.Equal(created.Id, result.Product.Id);
            Assert.Equal(created.Name, result.Product.Name);
            Assert.Equal(created.Price, result.Product.Price);
            Assert.Equal(created.Stock, result.Product.Stock);
        }

        [Fact]
        public async Task WhenProductDoesNotExist_ReturnsNotFound()
        {
            var service = CreateService();

            var result = await service.GetByIdAsync(999);

            Assert.Equal(ProductOperationStatus.NotFound, result.Status);
            Assert.Null(result.Product);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task WhenIdIsNotPositive_ThrowsDomainValidationException(int id)
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.GetByIdAsync(id));

            Assert.Equal("Product id must be greater than zero.", exception.Message);
        }
    }

    public class Create
    {
        [Fact]
        public async Task WithValidData_ReturnsMappedDtoWithGeneratedId()
        {
            var service = CreateService();

            var dto = await service.CreateAsync(new CreateProductRequest
            {
                Name = "  Progressive Lens  ",
                Description = "  Daily use  ",
                Price = 199.90m,
                Stock = 10
            });

            Assert.True(dto.Id > 0);
            Assert.Equal("Progressive Lens", dto.Name);
            Assert.Equal("Daily use", dto.Description);
            Assert.Equal(199.90m, dto.Price);
            Assert.Equal(10, dto.Stock);
        }

        [Fact]
        public async Task WhenNameIsInvalid_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.CreateAsync(new CreateProductRequest
                {
                    Name = "   ",
                    Description = null,
                    Price = 10m,
                    Stock = 1
                }));

            Assert.Equal("Name is required.", exception.Message);
        }

        [Fact]
        public async Task WhenPriceIsInvalid_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.CreateAsync(new CreateProductRequest
                {
                    Name = "Lens",
                    Description = null,
                    Price = 0m,
                    Stock = 1
                }));

            Assert.Equal("Price must be greater than zero.", exception.Message);
        }

        [Fact]
        public async Task WhenStockIsNegative_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.CreateAsync(new CreateProductRequest
                {
                    Name = "Lens",
                    Description = null,
                    Price = 10m,
                    Stock = -1
                }));

            Assert.Equal("Stock cannot be negative.", exception.Message);
        }

        [Fact]
        public async Task WhenDescriptionExceedsMaxLength_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.CreateAsync(new CreateProductRequest
                {
                    Name = "Lens",
                    Description = new string('d', Product.DescriptionMaxLength + 1),
                    Price = 10m,
                    Stock = 1
                }));

            Assert.Equal(
                $"Description cannot exceed {Product.DescriptionMaxLength} characters.",
                exception.Message);
        }
    }

    public class Update
    {
        [Fact]
        public async Task WhenProductExists_UpdatesDetailsAndPreservesStock()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest(stock: 15));

            var result = await service.UpdateAsync(created.Id, new UpdateProductRequest
            {
                Name = "  Updated Lens  ",
                Description = "  New description  ",
                Price = 49.99m
            });

            Assert.Equal(ProductOperationStatus.Success, result.Status);
            Assert.NotNull(result.Product);
            Assert.Equal(created.Id, result.Product.Id);
            Assert.Equal("Updated Lens", result.Product.Name);
            Assert.Equal("New description", result.Product.Description);
            Assert.Equal(49.99m, result.Product.Price);
            Assert.Equal(15, result.Product.Stock);
            Assert.Equal(created.CreatedAtUtc, result.Product.CreatedAtUtc);
        }

        [Fact]
        public async Task WhenProductDoesNotExist_ReturnsNotFound()
        {
            var service = CreateService();

            var result = await service.UpdateAsync(999, new UpdateProductRequest
            {
                Name = "Lens",
                Description = null,
                Price = 10m
            });

            Assert.Equal(ProductOperationStatus.NotFound, result.Status);
            Assert.Null(result.Product);
        }

        [Fact]
        public async Task WhenRequestIsInvalid_ThrowsDomainValidationException()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest());

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.UpdateAsync(created.Id, new UpdateProductRequest
                {
                    Name = "",
                    Description = null,
                    Price = 10m
                }));

            Assert.Equal("Name is required.", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task WhenIdIsNotPositive_ThrowsDomainValidationException(int id)
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.UpdateAsync(id, new UpdateProductRequest
                {
                    Name = "Lens",
                    Description = null,
                    Price = 10m
                }));

            Assert.Equal("Product id must be greater than zero.", exception.Message);
        }
    }

    public class Delete
    {
        [Fact]
        public async Task WhenProductExists_ReturnsSuccessAndRemovesProduct()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest());

            var deleteResult = await service.DeleteAsync(created.Id);
            var getResult = await service.GetByIdAsync(created.Id);

            Assert.Equal(ProductOperationStatus.Success, deleteResult.Status);
            Assert.Equal(ProductOperationStatus.NotFound, getResult.Status);
        }

        [Fact]
        public async Task WhenProductDoesNotExist_ReturnsNotFound()
        {
            var service = CreateService();

            var result = await service.DeleteAsync(999);

            Assert.Equal(ProductOperationStatus.NotFound, result.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task WhenIdIsNotPositive_ThrowsDomainValidationException(int id)
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.DeleteAsync(id));

            Assert.Equal("Product id must be greater than zero.", exception.Message);
        }
    }

    public class SearchByName
    {
        [Fact]
        public async Task WithValidFragment_ReturnsMatchingProducts()
        {
            var service = CreateService();
            await service.CreateAsync(ValidCreateRequest("Progressive Lens"));
            await service.CreateAsync(ValidCreateRequest("Contact Lens"));
            await service.CreateAsync(ValidCreateRequest("Frame Kit"));

            var results = await service.SearchByNameAsync("lens");

            Assert.Equal(2, results.Count);
            Assert.All(results, dto => Assert.Contains("Lens", dto.Name, StringComparison.OrdinalIgnoreCase));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task WhenFragmentIsEmpty_ThrowsDomainValidationException(string? fragment)
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.SearchByNameAsync(fragment!));

            Assert.Equal("Search name cannot be empty.", exception.Message);
        }
    }

    public class GetByStockRange
    {
        [Fact]
        public async Task WithValidRange_ReturnsProductsInRange()
        {
            var service = CreateService();
            await service.CreateAsync(ValidCreateRequest("Low", stock: 2));
            await service.CreateAsync(ValidCreateRequest("Mid", stock: 10));
            await service.CreateAsync(ValidCreateRequest("High", stock: 50));

            var results = await service.GetByStockRangeAsync(5, 20);

            Assert.Single(results);
            Assert.Equal("Mid", results[0].Name);
            Assert.Equal(10, results[0].Stock);
        }

        [Fact]
        public async Task WhenMinIsNegative_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.GetByStockRangeAsync(-1, 10));

            Assert.Equal("Minimum stock cannot be negative.", exception.Message);
        }

        [Fact]
        public async Task WhenMaxIsNegative_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.GetByStockRangeAsync(0, -1));

            Assert.Equal("Maximum stock cannot be negative.", exception.Message);
        }

        [Fact]
        public async Task WhenMinGreaterThanMax_ThrowsDomainValidationException()
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.GetByStockRangeAsync(20, 5));

            Assert.Equal("Minimum stock cannot be greater than maximum stock.", exception.Message);
        }
    }

    public class DecreaseStock
    {
        [Fact]
        public async Task WhenSufficientStock_ReturnsSuccessWithUpdatedStock()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest(stock: 10));

            var result = await service.DecreaseStockAsync(created.Id, 4);

            Assert.Equal(ProductOperationStatus.Success, result.Status);
            Assert.NotNull(result.Product);
            Assert.Equal(6, result.Product.Stock);
        }

        [Fact]
        public async Task WhenProductDoesNotExist_ReturnsNotFound()
        {
            var service = CreateService();

            var result = await service.DecreaseStockAsync(999, 1);

            Assert.Equal(ProductOperationStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task WhenStockIsInsufficient_ReturnsInsufficientStock()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest(stock: 3));

            var result = await service.DecreaseStockAsync(created.Id, 5);

            Assert.Equal(ProductOperationStatus.InsufficientStock, result.Status);
            Assert.Null(result.Product);

            var current = await service.GetByIdAsync(created.Id);
            Assert.Equal(3, current.Product!.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-2)]
        public async Task WhenQuantityIsNotPositive_ThrowsDomainValidationException(int quantity)
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest());

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.DecreaseStockAsync(created.Id, quantity));

            Assert.Equal("Quantity must be greater than zero.", exception.Message);
        }
    }

    public class IncreaseStock
    {
        [Fact]
        public async Task WhenValid_ReturnsSuccessWithUpdatedStock()
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest(stock: 10));

            var result = await service.IncreaseStockAsync(created.Id, 5);

            Assert.Equal(ProductOperationStatus.Success, result.Status);
            Assert.NotNull(result.Product);
            Assert.Equal(15, result.Product.Stock);
        }

        [Fact]
        public async Task WhenProductDoesNotExist_ReturnsNotFound()
        {
            var service = CreateService();

            var result = await service.IncreaseStockAsync(999, 1);

            Assert.Equal(ProductOperationStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task WhenOverflowWouldOccur_ReturnsOverflow()
        {
            var repository = new InMemoryProductRepository();
            var service = new ProductService(repository);
            var product = Product.Create("Overflow Lens", null, 10m, int.MaxValue);
            await repository.AddAsync(product);

            var result = await service.IncreaseStockAsync(product.Id, 1);

            Assert.Equal(ProductOperationStatus.Overflow, result.Status);
            Assert.Null(result.Product);

            var current = await service.GetByIdAsync(product.Id);
            Assert.Equal(int.MaxValue, current.Product!.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task WhenQuantityIsNotPositive_ThrowsDomainValidationException(int quantity)
        {
            var service = CreateService();
            var created = await service.CreateAsync(ValidCreateRequest());

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.IncreaseStockAsync(created.Id, quantity));

            Assert.Equal("Quantity must be greater than zero.", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public async Task WhenIdIsNotPositive_ThrowsDomainValidationException(int id)
        {
            var service = CreateService();

            var exception = await Assert.ThrowsAsync<DomainValidationException>(() =>
                service.IncreaseStockAsync(id, 1));

            Assert.Equal("Product id must be greater than zero.", exception.Message);
        }
    }

    private static ProductService CreateService() =>
        new(new InMemoryProductRepository());

    private static CreateProductRequest ValidCreateRequest(
        string name = "Progressive Lens",
        int stock = 10) =>
        new()
        {
            Name = name,
            Description = "Daily use",
            Price = 199.90m,
            Stock = stock
        };
}
