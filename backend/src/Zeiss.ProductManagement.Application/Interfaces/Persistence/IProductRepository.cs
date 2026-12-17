using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.Application.Interfaces.Persistence;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> SearchByNameAsync(string nameFragment, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetByStockRangeAsync(int minStock, int maxStock, CancellationToken cancellationToken = default);

    Task<StockAdjustmentStatus> DecreaseStockAsync(int id, int quantity, CancellationToken cancellationToken = default);

    Task<StockAdjustmentStatus> IncreaseStockAsync(int id, int quantity, CancellationToken cancellationToken = default);
}
