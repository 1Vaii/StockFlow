using Microsoft.EntityFrameworkCore;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Data;

public class StockFlowDbContext : DbContext
{
    public StockFlowDbContext(DbContextOptions<StockFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StorageLocation> StorageLocations => Set<StorageLocation>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(product => product.Sku)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(product => product.Sku)
                .IsUnique();

            entity.Property(product => product.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(product => product.Description)
                .HasMaxLength(500);

            entity.Property(product => product.MinimumStock)
                .IsRequired();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");

            entity.Property(category => category.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.HasIndex(category => category.Name)
                .IsUnique();

            entity.Property(category => category.Description)
                .HasMaxLength(500);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.ToTable("Warehouses");

            entity.Property(warehouse => warehouse.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(warehouse => warehouse.Code)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasIndex(warehouse => warehouse.Code)
                .IsUnique();

            entity.Property(warehouse => warehouse.Address)
                .HasMaxLength(500);
        });

        modelBuilder.Entity<StorageLocation>(entity =>
        {
            entity.ToTable("StorageLocations");

            entity.HasOne(storageLocation => storageLocation.Warehouse)
                .WithMany(warehouse => warehouse.StorageLocations)
                .HasForeignKey(storageLocation => storageLocation.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(storageLocation => new {storageLocation.WarehouseId, storageLocation.Code})
                .IsUnique();
            
            entity.Property(storageLocation => storageLocation.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(storageLocation => storageLocation.Code)
                .IsRequired()
                .HasMaxLength(50);
            
        });
        
        modelBuilder.Entity<User>(entity => 
        {
                entity.ToTable("Users");

                entity.Property(user => user.Username)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(user => user.Username)
                    .IsUnique();

                entity.Property(user => user.Email)
                    .IsRequired()
                    .HasMaxLength(255);
                
                entity.HasIndex(user => user.Email)
                    .IsUnique();

                entity.Property(user => user.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(user => user.Role)
                    .HasConversion<string>()
                    .HasMaxLength(50);

                entity.Property(user => user.CreatedAt)
                    .IsRequired();
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("StockItems");

            entity.HasOne(stockItem => stockItem.Product)
                .WithMany(product => product.StockItems)
                .HasForeignKey(stockItem => stockItem.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(stockItem => stockItem.Warehouse)
                .WithMany(warehouse => warehouse.StockItems)
                .HasForeignKey(stockItem => stockItem.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(stockItem => stockItem.StorageLocation)
                .WithMany(storageLocation => storageLocation.StockItems)
                .HasForeignKey(stockItem => stockItem.StorageLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(stockItem => stockItem.Quantity)
                .IsRequired();

            entity.Property(stockItem => stockItem.RowVersion)
                .IsRowVersion();

            entity.HasIndex(stockItem => new { stockItem.ProductId, stockItem.WarehouseId, stockItem.StorageLocationId })
                .IsUnique();
        });
        
        modelBuilder.Entity<StockMovement>(entity =>
        {
                entity.ToTable("StockMovements");

                entity.HasOne(stockMovement => stockMovement.Product)
                    .WithMany(product => product.StockMovements)
                    .HasForeignKey(stockMovement => stockMovement.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(stockMovement => stockMovement.CreatedByUser)
                    .WithMany(user => user.StockMovements)
                    .HasForeignKey(stockMovement => stockMovement.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(stockMovement => stockMovement.SourceWarehouse)
                    .WithMany(warehouse => warehouse.SourceStockMovements)
                    .HasForeignKey(stockMovement => stockMovement.SourceWarehouseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(stockMovement => stockMovement.SourceStorageLocation)
                    .WithMany(storageLocation => storageLocation.SourceStockMovements)
                    .HasForeignKey(stockMovement => stockMovement.SourceStorageLocationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(stockMovement => stockMovement.DestinationWarehouse)
                    .WithMany(warehouse => warehouse.DestinationStockMovements)
                    .HasForeignKey(stockMovement => stockMovement.DestinationWarehouseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(stockMovement => stockMovement.DestinationStorageLocation)
                    .WithMany(storageLocation => storageLocation.DestinationStockMovements)
                    .HasForeignKey(stockMovement => stockMovement.DestinationStorageLocationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(stockMovement => stockMovement.MovementType)
                    .IsRequired()
                    .HasConversion<string>()
                    .HasMaxLength(50);

                entity.Property(stockMovement => stockMovement.Quantity)
                    .IsRequired();

                entity.Property(stockMovement => stockMovement.Reason)
                    .HasMaxLength(500);

                entity.Property(stockMovement => stockMovement.CreatedAt)
                    .IsRequired();
        });
    }
}