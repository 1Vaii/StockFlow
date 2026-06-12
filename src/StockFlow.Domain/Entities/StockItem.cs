namespace StockFlow.Domain.Entities;

public class StockItem
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid StorageLocationId { get; set; }
    public int Quantity { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Product Product { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public StorageLocation StorageLocation { get; set; } = null!;
}