using StockFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Products.Queries.GetProductById;
namespace StockFlow.Infrastructure.Products.Queries.GetProductById;

public class GetProductByIdQuery : IGetProductByIdQuery
{
    private readonly StockFlowDbContext _dbContext;
    public GetProductByIdQuery(StockFlowDbContext stockFlowDbContext)
    {
        _dbContext = stockFlowDbContext;
    }

    public async Task<ProductDetailsDto?> GetProductByIdAsync(Guid productId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == productId)
            .Select(product => new ProductDetailsDto
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name,
                MinimumStock = product.MinimumStock,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}