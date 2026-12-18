using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Zeiss.ProductManagement.Application.DTOs.Products;

namespace Zeiss.ProductManagement.IntegrationTests;

public sealed class ProductsControllerTests : IClassFixture<ProductsApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _client;

    public ProductsControllerTests(ProductsApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        await CreateProductAsync("List Item", 10);

        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(JsonOptions);
        Assert.NotNull(products);
        Assert.NotEmpty(products);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreated()
    {
        var request = new CreateProductRequest
        {
            Name = "Created Product",
            Description = "A product",
            Price = 19.99m,
            Stock = 5
        };

        var response = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal("Created Product", created.Name);
        Assert.Equal($"/api/products/{created.Id}", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task Create_InvalidRequest_ReturnsBadRequest()
    {
        var request = new CreateProductRequest
        {
            Name = "",
            Description = null,
            Price = 10m,
            Stock = 1
        };

        var response = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_Existing_ReturnsOk()
    {
        var created = await CreateProductAsync("By Id", 3);

        var response = await _client.GetAsync($"/api/products/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var product = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(product);
        Assert.Equal(created.Id, product.Id);
    }

    [Fact]
    public async Task GetById_Missing_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/products/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ValidRequest_ReturnsOk()
    {
        var created = await CreateProductAsync("Before Update", 4);
        var request = new UpdateProductRequest
        {
            Name = "After Update",
            Description = "Updated",
            Price = 25.50m
        };

        var response = await _client.PutAsJsonAsync($"/api/products/{created.Id}", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal("After Update", updated.Name);
        Assert.Equal(created.Stock, updated.Stock);
    }

    [Fact]
    public async Task Update_Missing_ReturnsNotFound()
    {
        var request = new UpdateProductRequest
        {
            Name = "Ghost",
            Description = null,
            Price = 10m
        };

        var response = await _client.PutAsJsonAsync("/api/products/999999", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Existing_ReturnsNoContent()
    {
        var created = await CreateProductAsync("To Delete", 2);

        var response = await _client.DeleteAsync($"/api/products/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Missing_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/products/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DecrementStock_Success_ReturnsOk()
    {
        var created = await CreateProductAsync("Stock Down", 10);

        var response = await _client.PostAsync(
            $"/api/products/{created.Id}/decrement-stock/3",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var product = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(product);
        Assert.Equal(7, product.Stock);
    }

    [Fact]
    public async Task DecrementStock_Insufficient_ReturnsConflict()
    {
        var created = await CreateProductAsync("Low Stock", 2);

        var response = await _client.PostAsync(
            $"/api/products/{created.Id}/decrement-stock/5",
            null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task AddToStock_Success_ReturnsOk()
    {
        var created = await CreateProductAsync("Stock Up", 5);

        var response = await _client.PostAsync(
            $"/api/products/{created.Id}/add-to-stock/4",
            null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var product = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(product);
        Assert.Equal(9, product.Stock);
    }

    [Fact]
    public async Task Search_PartialName_ReturnsMatches()
    {
        await CreateProductAsync("ZEISS Lens Alpha", 1);
        await CreateProductAsync("Other Item", 1);

        var response = await _client.GetAsync("/api/products/search?name=Lens");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(JsonOptions);
        Assert.NotNull(products);
        Assert.Contains(products, product => product.Name.Contains("Lens", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task StockLevel_ValidRange_ReturnsOk()
    {
        await CreateProductAsync("In Range", 8);
        await CreateProductAsync("Out Of Range", 50);

        var response = await _client.GetAsync("/api/products/stock-level?min=5&max=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>(JsonOptions);
        Assert.NotNull(products);
        Assert.All(products, product => Assert.InRange(product.Stock, 5, 10));
    }

    [Fact]
    public async Task Search_EmptyName_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/products/search?name=");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task StockLevel_InvalidRange_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/products/stock-level?min=10&max=1");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task StockLevel_NegativeMin_ReturnsBadRequest()
    {
        var response = await _client.GetAsync("/api/products/stock-level?min=-1&max=5");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DecrementStock_ZeroQuantity_ReturnsBadRequest()
    {
        var created = await CreateProductAsync("Qty Zero", 5);

        var response = await _client.PostAsync(
            $"/api/products/{created.Id}/decrement-stock/0",
            null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<ProductDto> CreateProductAsync(string name, int stock)
    {
        var request = new CreateProductRequest
        {
            Name = name,
            Description = null,
            Price = 12.5m,
            Stock = stock
        };

        var response = await _client.PostAsJsonAsync("/api/products", request);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<ProductDto>(JsonOptions);
        Assert.NotNull(created);
        return created;
    }
}
