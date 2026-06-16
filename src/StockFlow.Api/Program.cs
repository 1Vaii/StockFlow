using StockFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Products.Queries.GetProducts;
using StockFlow.Application.Products.Queries.GetProductById;
using StockFlow.Infrastructure.Products.Queries.GetProducts;
using StockFlow.Infrastructure.Products.Queries.GetProductById;
using StockFlow.Api.Endpoints.Products;
using StockFlow.Application.Products.Commands.CreateProduct;
using StockFlow.Infrastructure.Products.Commands.CreateProduct;
using StockFlow.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<StockFlowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IGetProductsQuery, GetProductsQuery>();
builder.Services.AddScoped<IGetProductByIdQuery, GetProductByIdQuery>();
builder.Services.AddScoped<ICreateProductCommand, CreateProductCommand>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapProductEndpoints();

app.Run();