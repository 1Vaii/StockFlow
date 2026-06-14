namespace StockFlow.Application.Products.Commands.CreateProduct;

public class CreateProductRequest
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public int MinimumStock { get; set; }
}