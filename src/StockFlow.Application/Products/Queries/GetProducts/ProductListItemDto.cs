namespace StockFlow.Application.Products.Queries.GetProducts;

public class ProductListItemDto
{
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int MinimumStock { get; set; }
    public bool IsActive { get; set; }
}