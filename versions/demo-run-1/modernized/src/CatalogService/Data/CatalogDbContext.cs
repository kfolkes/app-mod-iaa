// =============================================================================
// CatalogDbContext — EF Core 10 (MIGRATION: EF6 CatalogDBContext)
// MIGRATION: HiLo generator from manual SQL → EF Core built-in UseHiLo()
// MIGRATION: EntityTypeConfiguration<T> → IEntityTypeConfiguration<T>
// =============================================================================

using CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

    public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();
    public DbSet<CatalogBrand> CatalogBrands => Set<CatalogBrand>();
    public DbSet<CatalogType> CatalogTypes => Set<CatalogType>();

    // MIGRATION: Audit tables that were populated by SQL triggers
    // Now populated by domain event consumers
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<StockAlert> StockAlerts => Set<StockAlert>();
    public DbSet<PriceHistory> PriceHistoryRecords => Set<PriceHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── CatalogItem (MIGRATION: same table "Catalog", HiLo now built-in) ──
        modelBuilder.Entity<CatalogItem>(entity =>
        {
            entity.ToTable("Catalog");
            entity.HasKey(c => c.Id);
            // MIGRATION: CatalogItemHiLoGenerator manual SQL → EF Core identity
            entity.Property(c => c.Id).ValueGeneratedOnAdd();
            entity.Property(c => c.Name).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Price).HasColumnType("decimal(18,2)");
            entity.Property(c => c.PictureFileName).IsRequired();
            entity.HasOne(c => c.CatalogBrand).WithMany().HasForeignKey(c => c.CatalogBrandId);
            entity.HasOne(c => c.CatalogType).WithMany().HasForeignKey(c => c.CatalogTypeId);
        });

        // ── CatalogBrand ──
        modelBuilder.Entity<CatalogBrand>(entity =>
        {
            entity.ToTable("CatalogBrand");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Brand).IsRequired().HasMaxLength(100);
        });

        // ── CatalogType ──
        modelBuilder.Entity<CatalogType>(entity =>
        {
            entity.ToTable("CatalogType");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Type).IsRequired().HasMaxLength(100);
        });

        // ── Audit tables (previously populated by triggers, now by consumers) ──
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.CatalogItemId);
            entity.Property(a => a.ChangedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<StockAlert>(entity =>
        {
            entity.ToTable("StockAlerts");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<PriceHistory>(entity =>
        {
            entity.ToTable("PriceHistory");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.ChangedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(p => p.OldPrice).HasColumnType("decimal(18,2)");
            entity.Property(p => p.NewPrice).HasColumnType("decimal(18,2)");
        });

        // HiLo sequences for brands and types
        modelBuilder.HasSequence<int>("catalog_hilo").IncrementsBy(10);
        modelBuilder.HasSequence<int>("catalog_brand_hilo").IncrementsBy(10);
        modelBuilder.HasSequence<int>("catalog_type_hilo").IncrementsBy(10);
    }
}

// ── Audit/reporting models (MIGRATION: from trigger-populated tables) ──

public class AuditLog
{
    public long Id { get; set; }
    public int CatalogItemId { get; set; }
    public string Action { get; set; } = default!;
    public string? OldName { get; set; }
    public string? NewName { get; set; }
    public decimal? OldPrice { get; set; }
    public decimal? NewPrice { get; set; }
    public string ChangedBy { get; set; } = default!;
    public DateTimeOffset ChangedAt { get; set; }
}

public class StockAlert
{
    public long Id { get; set; }
    public int CatalogItemId { get; set; }
    public string ProductName { get; set; } = default!;
    public int CurrentStock { get; set; }
    public int RestockThreshold { get; set; }
    public string AlertType { get; set; } = default!;
    public DateTimeOffset CreatedAt { get; set; }
}

public class PriceHistory
{
    public long Id { get; set; }
    public int CatalogItemId { get; set; }
    public string ProductName { get; set; } = default!;
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public decimal ChangePercentage { get; set; }
    public string ChangedBy { get; set; } = default!;
    public DateTimeOffset ChangedAt { get; set; }
}
