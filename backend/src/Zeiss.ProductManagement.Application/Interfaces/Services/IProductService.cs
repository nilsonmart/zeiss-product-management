using Zeiss.ProductManagement.Application.Common;
using Zeiss.ProductManagement.Application.DTOs.Products;

namespace Zeiss.ProductManagement.Application.Interfaces.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProductOperationResult> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

    Task<ProductOperationResult> UpdateAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductOperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductDto>> SearchByNameAsync(
        string nameFragment,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductDto>> GetByStockRangeAsync(
        int minStock,
        int maxStock,
        CancellationToken cancellationToken = default);

    Task<ProductOperationResult> DecreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default);

    Task<ProductOperationResult> IncreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default);
}
