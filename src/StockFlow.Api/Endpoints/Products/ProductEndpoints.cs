using StockFlow.Application.Products.Queries.GetProducts;
using StockFlow.Application.Products.Queries.GetProductById;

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

        app.MapGet("/api/products/{id}", async (
            Guid id,
            IGetProductByIdQuery getProductByIdQuery,
            CancellationToken cancellationToken) =>
        {
            var product = await getProductByIdQuery.GetProductByIdAsync(id, cancellationToken);
            
            return product is null
                ? Results.NotFound()
                : Results.Ok(product);
        });
    }
}