using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Products.Commands.CreateProduct;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Products.Commands.CreateProduct;

public class CreateProductCommand : ICreateProductCommand
{
    private readonly StockFlowDbContext _dbContext;

    public CreateProductCommand(StockFlowDbContext stockFlowDbContext)
    {
        _dbContext = stockFlowDbContext;
    }

    public async Task<CreateProductResult> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        ValidateRequest(request);

        var categoryExists = await _dbContext.Categories
            .AnyAsync(category => category.Id == request.CategoryId, cancellationToken);
        
        if (!categoryExists)
        {
            throw new ValidationException("The category does not exist.");
        }
        
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Sku = request.Sku,
            Name = request.Name,
            Description = request.Description,
            CategoryId = request.CategoryId,
            MinimumStock = request.MinimumStock,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
            _dbContext.Products.Add(product);
            
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new CreateProductResult
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                MinimumStock = product.MinimumStock,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };
    }

    private static void ValidateRequest(CreateProductRequest request)
    {
        if (request is null)
        {
            throw new ValidationException("The request is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Sku))
        {
            throw new ValidationException("The SKU is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ValidationException("The name is required.");
        }

        if (request.CategoryId == Guid.Empty)
        {
            throw new ValidationException("The category is required.");
        }

        if (request.MinimumStock < 0)
        {
            throw new ValidationException("Minimum stock cannot be negative.");
        }
    }
}