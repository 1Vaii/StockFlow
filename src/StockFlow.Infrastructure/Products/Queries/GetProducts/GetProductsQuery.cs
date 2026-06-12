namespace StockFlow.Infrastructure.Products.Queries.GetProducts;
using StockFlow.Application.Products.Queries.GetProducts;
using StockFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
public class GetProductsQuery : IGetProductsQuery
{
    private readonly StockFlowDbContext _dbContext;

    public GetProductsQuery(StockFlowDbContext stockFlowDbContext)
    {
        _dbContext = stockFlowDbContext;
    }

    public async Task<IReadOnlyList<ProductListItemDto>> GetProductsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .Select(product => new ProductListItemDto
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                Description = product.Description,
                CategoryName = product.Category.Name,
                MinimumStock = product.MinimumStock,
                IsActive = product.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}