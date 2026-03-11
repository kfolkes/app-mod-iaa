// =============================================================================
// MassTransit Consumers — replace SQL Server triggers with async event handlers
// MIGRATION: trg_CatalogItem_AuditLog   → AuditLogConsumer
// MIGRATION: trg_Inventory_StockAlert    → StockAlertConsumer
// MIGRATION: trg_CatalogItem_PriceHistory → PriceHistoryConsumer
// =============================================================================

using CatalogService.Data;
using eShop.Shared.Events;
using MassTransit;

namespace CatalogService.Consumers;

// MIGRATION: Replaces trg_CatalogItem_AuditLog trigger
// Writes audit log records to the database when catalog items change
public class AuditLogConsumer : IConsumer<CatalogItemChangedEvent>
{
    private readonly CatalogDbContext _db;
    private readonly ILogger<AuditLogConsumer> _logger;

    public AuditLogConsumer(CatalogDbContext db, ILogger<AuditLogConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<CatalogItemChangedEvent> context)
    {
        var evt = context.Message;

        _db.AuditLogs.Add(new AuditLog
        {
            CatalogItemId = evt.CatalogItemId,
            Action = evt.Action,
            OldName = evt.OldName,
            NewName = evt.NewName,
            OldPrice = evt.OldPrice,
            NewPrice = evt.NewPrice,
            ChangedBy = evt.ChangedBy,
            ChangedAt = evt.Timestamp
        });

        await _db.SaveChangesAsync(context.CancellationToken);
        _logger.LogInformation("Audit log: {Action} on CatalogItem {Id} by {User}",
            evt.Action, evt.CatalogItemId, evt.ChangedBy);
    }
}

// MIGRATION: Replaces trg_Inventory_StockAlert trigger
// Records stock alerts when inventory drops below restock threshold
public class StockAlertConsumer : IConsumer<StockLevelChangedEvent>
{
    private readonly CatalogDbContext _db;
    private readonly ILogger<StockAlertConsumer> _logger;

    public StockAlertConsumer(CatalogDbContext db, ILogger<StockAlertConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<StockLevelChangedEvent> context)
    {
        var evt = context.Message;

        _db.StockAlerts.Add(new StockAlert
        {
            CatalogItemId = evt.CatalogItemId,
            ProductName = evt.ProductName,
            CurrentStock = evt.NewStock,
            RestockThreshold = evt.RestockThreshold,
            AlertType = evt.AlertType,
            CreatedAt = evt.Timestamp
        });

        await _db.SaveChangesAsync(context.CancellationToken);
        _logger.LogWarning("Stock alert: {AlertType} for {Product} — stock={Stock}, threshold={Threshold}",
            evt.AlertType, evt.ProductName, evt.NewStock, evt.RestockThreshold);
    }
}

// MIGRATION: Replaces trg_CatalogItem_PriceHistory trigger
// Records price change history for audit and analytics
public class PriceHistoryConsumer : IConsumer<PriceChangedEvent>
{
    private readonly CatalogDbContext _db;
    private readonly ILogger<PriceHistoryConsumer> _logger;

    public PriceHistoryConsumer(CatalogDbContext db, ILogger<PriceHistoryConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PriceChangedEvent> context)
    {
        var evt = context.Message;

        _db.PriceHistoryRecords.Add(new PriceHistory
        {
            CatalogItemId = evt.CatalogItemId,
            ProductName = evt.ProductName,
            OldPrice = evt.OldPrice,
            NewPrice = evt.NewPrice,
            ChangePercentage = evt.ChangePercentage,
            ChangedBy = evt.ChangedBy,
            ChangedAt = evt.Timestamp
        });

        await _db.SaveChangesAsync(context.CancellationToken);
        _logger.LogInformation("Price history: {Product} changed from {Old:C} to {New:C} ({Pct:F1}%)",
            evt.ProductName, evt.OldPrice, evt.NewPrice, evt.ChangePercentage);
    }
}
