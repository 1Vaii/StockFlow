using StockFlow.Domain.Enums;
namespace StockFlow.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public StockMovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public Guid? SourceWarehouseId { get; set; }
    public Guid? SourceStorageLocationId { get; set; }
    public Guid? DestinationWarehouseId { get; set; }
    public Guid? DestinationStorageLocationId { get; set; }
    public string? Reason { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}