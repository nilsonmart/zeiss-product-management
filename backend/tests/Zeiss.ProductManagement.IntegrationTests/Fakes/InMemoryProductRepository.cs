using System.Reflection;
using Zeiss.ProductManagement.Application.Interfaces.Persistence;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.IntegrationTests.Fakes;

internal sealed class InMemoryProductRepository : IProductRepository
{
    private readonly object _sync = new();
    private readonly Dictionary<int, Product> _products = new();
    private int _nextId = 1;

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            IReadOnlyList<Product> products = _products.Values
                .OrderBy(product => product.Id)
                .Select(Clone)
                .ToList();

            return Task.FromResult(products);
        }
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(
                _products.TryGetValue(id, out var product) ? Clone(product) : null);
        }
    }

    public Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        lock (_sync)
        {
            var id = _nextId++;
            AssignId(product, id);
            _products[id] = Clone(product);
            return Task.FromResult(Clone(product));
        }
    }

    public Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        lock (_sync)
        {
            if (!_products.TryGetValue(product.Id, out var existing))
            {
                return Task.FromResult(false);
            }

            existing.UpdateDetails(product.Name, product.Description, product.Price);
            _products[product.Id] = Clone(existing);
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_products.Remove(id));
        }
    }

    public Task<IReadOnlyList<Product>> SearchByNameAsync(
        string nameFragment,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameFragment);

        lock (_sync)
        {
            var fragment = nameFragment.Trim();

            IReadOnlyList<Product> products = _products.Values
                .Where(product => product.Name.Contains(fragment, StringComparison.OrdinalIgnoreCase))
                .OrderBy(product => product.Id)
                .Select(Clone)
                .ToList();

            return Task.FromResult(products);
        }
    }

    public Task<IReadOnlyList<Product>> GetByStockRangeAsync(
        int minStock,
        int maxStock,
        CancellationToken cancellationToken = default)
    {
        if (minStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minStock), minStock, "minStock cannot be negative.");
        }

        if (maxStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxStock), maxStock, "maxStock cannot be negative.");
        }

        if (minStock > maxStock)
        {
            throw new ArgumentException("minStock cannot be greater than maxStock.", nameof(minStock));
        }

        lock (_sync)
        {
            IReadOnlyList<Product> products = _products.Values
                .Where(product => product.Stock >= minStock && product.Stock <= maxStock)
                .OrderBy(product => product.Id)
                .Select(Clone)
                .ToList();

            return Task.FromResult(products);
        }
    }

    public Task<StockAdjustmentStatus> DecreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveQuantity(quantity);

        lock (_sync)
        {
            if (!_products.TryGetValue(id, out var product))
            {
                return Task.FromResult(StockAdjustmentStatus.NotFound);
            }

            if (product.Stock < quantity)
            {
                return Task.FromResult(StockAdjustmentStatus.InsufficientStock);
            }

            product.DecreaseStock(quantity);
            _products[id] = Clone(product);
            return Task.FromResult(StockAdjustmentStatus.Success);
        }
    }

    public Task<StockAdjustmentStatus> IncreaseStockAsync(
        int id,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        EnsurePositiveQuantity(quantity);

        lock (_sync)
        {
            if (!_products.TryGetValue(id, out var product))
            {
                return Task.FromResult(StockAdjustmentStatus.NotFound);
            }

            if (product.Stock > int.MaxValue - quantity)
            {
                return Task.FromResult(StockAdjustmentStatus.Overflow);
            }

            product.AddStock(quantity);
            _products[id] = Clone(product);
            return Task.FromResult(StockAdjustmentStatus.Success);
        }
    }

    private static Product Clone(Product source)
    {
        var clone = Product.Create(source.Name, source.Description, source.Price, source.Stock);
        AssignId(clone, source.Id);
        SetPrivateDate(clone, nameof(Product.CreatedAtUtc), source.CreatedAtUtc);
        SetPrivateDate(clone, nameof(Product.UpdatedAtUtc), source.UpdatedAtUtc);
        return clone;
    }

    private static void AssignId(Product product, int id)
    {
        var property = typeof(Product).GetProperty(nameof(Product.Id))
            ?? throw new InvalidOperationException("Product.Id was not found.");

        var setter = property.GetSetMethod(nonPublic: true)
            ?? throw new InvalidOperationException("Product.Id setter was not found.");

        setter.Invoke(product, [id]);
    }

    private static void SetPrivateDate(Product product, string propertyName, DateTime value)
    {
        var property = typeof(Product).GetProperty(propertyName)
            ?? throw new InvalidOperationException($"{propertyName} was not found.");

        var setter = property.GetSetMethod(nonPublic: true)
            ?? throw new InvalidOperationException($"{propertyName} setter was not found.");

        setter.Invoke(product, [value]);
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
}
