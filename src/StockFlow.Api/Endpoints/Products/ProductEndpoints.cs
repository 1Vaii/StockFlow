using StockFlow.Application.Products.Queries.GetProducts;

namespace StockFlow.Api.Endpoints.Products;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        app.MapGet("/api/products", async (
            IGetProductsQuery getProductsQuery,
            CancellationToken cancellationToken) =>
        {
            var products = await getProductsQuery.GetProductsAsync(cancellationToken);

            return Results.Ok(products);
        });
    }
}