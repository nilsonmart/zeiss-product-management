namespace Zeiss.ProductManagement.Domain.Exceptions;

public sealed class InsufficientStockException : DomainException
{
    public int AvailableStock { get; }
    public int RequestedQuantity { get; }

    public InsufficientStockException(int availableStock, int requestedQuantity)
        : base($"Insufficient stock. Available: {availableStock}, requested: {requestedQuantity}.")
    {
        AvailableStock = availableStock;
        RequestedQuantity = requestedQuantity;
    }
}
