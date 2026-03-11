// MIGRATION: Stock data extracted from CatalogDBContext into Inventory bounded context
using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();
    public DbSet<StockAlert> StockAlerts => Set<StockAlert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("Inventory");
            entity.HasKey(i => i.Id);
            entity.HasIndex(i => i.CatalogItemId).IsUnique();
            entity.Property(i => i.ProductName).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<StockReservation>(entity =>
        {
            entity.ToTable("StockReservations");
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.CatalogItemId);
            entity.Property(r => r.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<StockAlert>(entity =>
        {
            entity.ToTable("StockAlerts");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.AlertTimestamp).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
