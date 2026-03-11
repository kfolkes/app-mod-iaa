// =============================================================================
// Domain Events — replaces SQL triggers with in-app event publishing
// MIGRATION: trg_CatalogItem_AuditLog → CatalogItemChangedEvent
// MIGRATION: trg_Inventory_StockAlert → StockLevelChangedEvent
// MIGRATION: trg_CatalogItem_PriceHistory → PriceChangedEvent
// =============================================================================

namespace eShop.Shared.Events;

/// <summary>
/// Published when a catalog item is created, updated, or deleted.
/// Replaces: trg_CatalogItem_AuditLog trigger
/// Consumer: AuditLogConsumer (Reporting Service) via Service Bus
/// </summary>
public record CatalogItemChangedEvent
{
    public int CatalogItemId { get; init; }
    public string Action { get; init; } = default!; // INSERT, UPDATE, DELETE
    public string? OldName { get; init; }
    public string? NewName { get; init; }
    public decimal? OldPrice { get; init; }
    public decimal? NewPrice { get; init; }
    public string ChangedBy { get; init; } = default!;
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
    public Guid CorrelationId { get; init; } = Guid.NewGuid();
}

/// <summary>
/// Published when stock level changes and crosses the restock threshold.
/// Replaces: trg_Inventory_StockAlert trigger
/// Consumer: StockAlertConsumer (Inventory Service) via Event Hubs
/// </summary>
public record StockLevelChangedEvent
{
    public int CatalogItemId { get; init; }
    public string ProductName { get; init; } = default!;
    public int OldStock { get; init; }
    public int NewStock { get; init; }
    public int RestockThreshold { get; init; }
    public string AlertType { get; init; } = default!; // LOW_STOCK, OUT_OF_STOCK, RESTOCKED
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
    public Guid CorrelationId { get; init; } = Guid.NewGuid();
}

/// <summary>
/// Published when a catalog item price changes.
/// Replaces: trg_CatalogItem_PriceHistory trigger
/// Consumer: PriceHistoryConsumer (Reporting Service) via Service Bus
/// </summary>
public record PriceChangedEvent
{
    public int CatalogItemId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal OldPrice { get; init; }
    public decimal NewPrice { get; init; }
    public decimal ChangePercentage { get; init; }
    public string ChangedBy { get; init; } = default!;
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
    public Guid CorrelationId { get; init; } = Guid.NewGuid();
}

/// <summary>
/// Command to process an inventory reservation.
/// Sent via Service Bus direct exchange.
/// </summary>
public record ProcessInventoryReservation
{
    public int CatalogItemId { get; init; }
    public int Quantity { get; init; }
    public string RequestedBy { get; init; } = default!;
    public Guid CorrelationId { get; init; } = Guid.NewGuid();
}

/// <summary>
/// Command to generate a report.
/// Sent via Service Bus direct exchange.
/// </summary>
public record GenerateReportCommand
{
    public string ReportType { get; init; } = default!; // AUDIT, PRICE_HISTORY, STOCK_ALERTS
    public DateTimeOffset? From { get; init; }
    public DateTimeOffset? To { get; init; }
    public string RequestedBy { get; init; } = default!;
    public Guid CorrelationId { get; init; } = Guid.NewGuid();
}
