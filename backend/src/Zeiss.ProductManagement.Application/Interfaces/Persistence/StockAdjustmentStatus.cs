namespace Zeiss.ProductManagement.Application.Interfaces.Persistence;

public enum StockAdjustmentStatus
{
    Success,
    NotFound,
    InsufficientStock,
    Overflow
}
