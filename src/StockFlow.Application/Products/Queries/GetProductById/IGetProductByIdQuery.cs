namespace StockFlow.Application.Products.Queries.GetProductById;

public interface IGetProductByIdQuery
{
    Task<ProductDetailsDto?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken);
}