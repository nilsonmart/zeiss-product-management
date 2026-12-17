using Zeiss.ProductManagement.Application.Common;
using Zeiss.ProductManagement.Application.DTOs.Products;
using Zeiss.ProductManagement.Application.Interfaces.Persistence;
using Zeiss.ProductManagement.Application.Interfaces.Services;
using Zeiss.ProductManagement.Domain.Entities;
using Zeiss.ProductManagement.Domain.Exceptions;

namespace Zeiss.ProductManagement.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductOperationResult> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveId(id);

        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return ProductOperationResult.NotFound();
        }

        return ProductOperationResult.Success(MapToDto(product));
    }

    public async Task<ProductDto> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = Product.Create(
            request.Name,
            request.Description,
            request.Price,
            request.Stock);

        var created = await _productRepository.AddAsync(product, cancellationToken);
        return MapToDto(created);
    }

    public async Task<ProductOperationResult> UpdateAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsurePositiveId(id);

        var existing = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return ProductOperationResult.NotFound();
        }

        // Validate via Domain. Repository.UpdateAsync reloads the tracked entity and
        // applies UpdateDetails again; re-fetch afterwards for accurate UpdatedAtUtc.
        existing.UpdateDetails(request.Name, request.Description, request.Price);

        var updated = await _productRepository.UpdateAsync(existing, cancellationToken);
        if (!updated)
        {
            return ProductOperationResult.NotFound();
        }

        var persisted = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (persisted is null)
        {
            return ProductOperationResult.NotFound();
        }

        return ProductOperationResult.Success(MapToDto(persisted));
    }

    public async Task<ProductOperationResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveId(id);

        var deleted = await _productRepository.DeleteAsync(id, cancellationToken);
        return deleted
            ? ProductOperationResult.Success()
            : ProductOperationResult.NotFound();
    }

    public async Task<IReadOnlyList<ProductDto>> SearchByNameAsync(
        string nameFragment,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nameFragment))
        {
            throw new DomainValidationException("Search name cannot be empty.");
        }

        var products = await _productRepository.SearchByNameAsync(nameFragment, cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<ProductDto>> GetByStockRangeAsync(
        int minStock,
        int maxStock,
        CancellationToken cancellationToken = default)
    {
        if (minStock < 0)
        {
            throw new DomainValidationException("Minimum stock cannot be negative.");
        }

        if (maxStock < 0)
        {
            throw new DomainValidationException("Maximum stock cannot be negative.");
        }

        if (minStock > maxStock)
        {
            throw new DomainValidationException("Minimum stock cannot be greater than maximum stock.");
        }

        var products = await _productRepository.GetByStockRangeAsync(minStock, maxStock, cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    public async Task<ProductOperationResult> DecreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveId(id);
        EnsurePositiveQuantity(quantity);

        var status = await _productRepository.DecreaseStockAsync(id, quantity, cancellationToken);
        return await MapStockAdjustmentAsync(id, status, cancellationToken);
    }

    public async Task<ProductOperationResult> IncreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveId(id);
        EnsurePositiveQuantity(quantity);

        var status = await _productRepository.IncreaseStockAsync(id, quantity, cancellationToken);
        return await MapStockAdjustmentAsync(id, status, cancellationToken);
    }

    private async Task<ProductOperationResult> MapStockAdjustmentAsync(
        int id,
        StockAdjustmentStatus status,
        CancellationToken cancellationToken)
    {
        return status switch
        {
            StockAdjustmentStatus.Success => await LoadSuccessResultAsync(id, cancellationToken),
            StockAdjustmentStatus.NotFound => ProductOperationResult.NotFound(),
            StockAdjustmentStatus.InsufficientStock => ProductOperationResult.InsufficientStock(),
            StockAdjustmentStatus.Overflow => ProductOperationResult.Overflow(),
            _ => throw new InvalidOperationException($"Unexpected stock adjustment status: {status}.")
        };
    }

    private async Task<ProductOperationResult> LoadSuccessResultAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null
            ? ProductOperationResult.NotFound()
            : ProductOperationResult.Success(MapToDto(product));
    }

    private static void EnsurePositiveId(int id)
    {
        if (id <= 0)
        {
            throw new DomainValidationException("Product id must be greater than zero.");
        }
    }

    private static void EnsurePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainValidationException("Quantity must be greater than zero.");
        }
    }

    private static ProductDto MapToDto(Product product) =>
        new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CreatedAtUtc = product.CreatedAtUtc,
            UpdatedAtUtc = product.UpdatedAtUtc
        };
}
