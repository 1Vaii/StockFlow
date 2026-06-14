namespace StockFlow.Application.Products.Commands.CreateProduct;

public interface ICreateProductCommand
{
    Task<CreateProductResult> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);
}