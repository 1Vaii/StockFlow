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
    public User CreatedByUser { get; set; } = null!;
    public Warehouse SourceWarehouse { get; set; } = null!;
    public StorageLocation SourceStorageLocation { get; set; } = null!;
    public Warehouse DestinationWarehouse { get; set; } = null!;
    public StorageLocation DestinationStorageLocation { get; set; } = null!;
    public Product Product { get; set; } = null!;
}