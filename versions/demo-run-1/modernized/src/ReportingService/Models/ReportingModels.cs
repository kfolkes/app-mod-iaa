// MIGRATION: Audit/history tables from trigger-populated → event-driven models
namespace ReportingService.Models;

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
    public Guid CorrelationId { get; set; }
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

public class StockAlertRecord
{
    public long Id { get; set; }
    public int CatalogItemId { get; set; }
    public string ProductName { get; set; } = default!;
    public int OldStock { get; set; }
    public int NewStock { get; set; }
    public int RestockThreshold { get; set; }
    public string AlertType { get; set; } = default!;
    public DateTimeOffset AlertTimestamp { get; set; }
}
