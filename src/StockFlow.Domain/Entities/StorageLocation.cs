namespace StockFlow.Domain.Entities;

public class StorageLocation
{
    public Guid Id { get; set; }
    public Guid WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
    public ICollection<StockMovement> SourceStockMovements { get; set; } = new List<StockMovement>();
    public ICollection<StockMovement> DestinationStockMovements { get; set; } = new List<StockMovement>();
}