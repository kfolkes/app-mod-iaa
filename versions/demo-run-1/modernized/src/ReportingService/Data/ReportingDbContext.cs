using ReportingService.Models;
using Microsoft.EntityFrameworkCore;

namespace ReportingService.Data;

public class ReportingDbContext : DbContext
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options) : base(options) { }

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<PriceHistory> PriceHistoryRecords => Set<PriceHistory>();
    public DbSet<StockAlertRecord> StockAlerts => Set<StockAlertRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.CatalogItemId);
            entity.HasIndex(a => a.ChangedAt);
        });

        modelBuilder.Entity<PriceHistory>(entity =>
        {
            entity.ToTable("PriceHistory");
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.CatalogItemId);
            entity.Property(p => p.OldPrice).HasColumnType("decimal(18,2)");
            entity.Property(p => p.NewPrice).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<StockAlertRecord>(entity =>
        {
            entity.ToTable("StockAlerts");
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.CatalogItemId);
        });
    }
}
