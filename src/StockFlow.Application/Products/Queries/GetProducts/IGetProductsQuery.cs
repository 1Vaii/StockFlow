namespace StockFlow.Application.Products.Queries.GetProducts;

public interface IGetProductsQuery
{
    Task<IReadOnlyList<ProductListItemDto>> GetProductsAsync(CancellationToken cancellationToken);
}