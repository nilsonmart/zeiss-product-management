using Microsoft.EntityFrameworkCore;
using Zeiss.ProductManagement.Application.Interfaces.Persistence;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _dbContext;

    public ProductRepository(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .OrderBy(product => product.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        await _dbContext.Products.AddAsync(product, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        var existing = await _dbContext.Products
            .FirstOrDefaultAsync(candidate => candidate.Id == product.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        existing.UpdateDetails(product.Name, product.Description, product.Price);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var affected = await _dbContext.Products
            .Where(product => product.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }

    public async Task<IReadOnlyList<Product>> SearchByNameAsync(
        string nameFragment,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameFragment);

        var pattern = $"%{EscapeLikePattern(nameFragment.Trim())}%";

        return await _dbContext.Products
            .AsNoTracking()
            .Where(product => EF.Functions.Like(product.Name, pattern, "\\"))
            .OrderBy(product => product.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByStockRangeAsync(
        int minStock,
        int maxStock,
        CancellationToken cancellationToken = default)
    {
        if (minStock < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minStock),
                minStock,
                "minStock cannot be negative.");
        }

        if (maxStock < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxStock),
                maxStock,
                "maxStock cannot be negative.");
        }

        if (minStock > maxStock)
        {
            throw new ArgumentException(
                "minStock cannot be greater than maxStock.",
                nameof(minStock));
        }

        return await _dbContext.Products
            .AsNoTracking()
            .Where(product => product.Stock >= minStock && product.Stock <= maxStock)
            .OrderBy(product => product.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<StockAdjustmentStatus> DecreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveQuantity(quantity);

        var affected = await _dbContext.Products
            .Where(product => product.Id == id && product.Stock >= quantity)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(product => product.Stock, product => product.Stock - quantity)
                    .SetProperty(product => product.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (affected > 0)
        {
            return StockAdjustmentStatus.Success;
        }

        var exists = await _dbContext.Products
            .AnyAsync(product => product.Id == id, cancellationToken);

        return exists
            ? StockAdjustmentStatus.InsufficientStock
            : StockAdjustmentStatus.NotFound;
    }

    public async Task<StockAdjustmentStatus> IncreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveQuantity(quantity);

        var affected = await _dbContext.Products
            .Where(product => product.Id == id && product.Stock <= int.MaxValue - quantity)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(product => product.Stock, product => product.Stock + quantity)
                    .SetProperty(product => product.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);

        if (affected > 0)
        {
            return StockAdjustmentStatus.Success;
        }

        var exists = await _dbContext.Products
            .AnyAsync(product => product.Id == id, cancellationToken);

        return exists
            ? StockAdjustmentStatus.Overflow
            : StockAdjustmentStatus.NotFound;
    }

    private static void EnsurePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                quantity,
                "Quantity must be greater than zero.");
        }
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal)
            .Replace("[", "\\[", StringComparison.Ordinal);
    }
}
