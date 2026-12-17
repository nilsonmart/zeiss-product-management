namespace Zeiss.ProductManagement.Application.DTOs.Products;

public sealed class UpdateProductRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public decimal Price { get; init; }
}
