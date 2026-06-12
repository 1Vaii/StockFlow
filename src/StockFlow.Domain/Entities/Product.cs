namespace StockFlow.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public int MinimumStock { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
	public Category Category { get; set; } = null!;
	public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
	public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}