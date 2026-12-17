using Zeiss.ProductManagement.Application.DTOs.Products;

namespace Zeiss.ProductManagement.Application.Common;

public sealed class ProductOperationResult
{
    private ProductOperationResult(ProductOperationStatus status, ProductDto? product)
    {
        Status = status;
        Product = product;
    }

    public ProductOperationStatus Status { get; }

    public ProductDto? Product { get; }

    public bool IsSuccess => Status == ProductOperationStatus.Success;

    public static ProductOperationResult Success(ProductDto? product = null) =>
        new(ProductOperationStatus.Success, product);

    public static ProductOperationResult NotFound() =>
        new(ProductOperationStatus.NotFound, null);

    public static ProductOperationResult InsufficientStock() =>
        new(ProductOperationStatus.InsufficientStock, null);

    public static ProductOperationResult Overflow() =>
        new(ProductOperationStatus.Overflow, null);
}
