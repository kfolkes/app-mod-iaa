// =============================================================================
// Reporting Consumers — event-driven replacements for SQL triggers
// MIGRATION: trg_CatalogItem_AuditLog → AuditLogConsumer
// MIGRATION: trg_CatalogItem_PriceHistory → PriceHistoryConsumer
// MIGRATION: trg_Inventory_StockAlert → StockAlertConsumer
// =============================================================================

using ReportingService.Data;
using ReportingService.Models;
using eShop.Shared.Events;
using MassTransit;

namespace ReportingService.Consumers;

public class AuditLogConsumer : IConsumer<CatalogItemChangedEvent>
{
    private readonly ReportingDbContext _db;
    private readonly ILogger<AuditLogConsumer> _logger;

    public AuditLogConsumer(ReportingDbContext db, ILogger<AuditLogConsumer> logger)
    { _db = db; _logger = logger; }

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
            ChangedAt = evt.Timestamp,
            CorrelationId = evt.CorrelationId
        });
        await _db.SaveChangesAsync(context.CancellationToken);
        _logger.LogInformation("Audit: {Action} on item {Id} by {User}", evt.Action, evt.CatalogItemId, evt.ChangedBy);
    }
}

public class PriceHistoryConsumer : IConsumer<PriceChangedEvent>
{
    private readonly ReportingDbContext _db;
    private readonly ILogger<PriceHistoryConsumer> _logger;

    public PriceHistoryConsumer(ReportingDbContext db, ILogger<PriceHistoryConsumer> logger)
    { _db = db; _logger = logger; }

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
        _logger.LogInformation("Price history: item {Id} ${Old} → ${New}", evt.CatalogItemId, evt.OldPrice, evt.NewPrice);
    }
}

public class StockAlertConsumer : IConsumer<StockLevelChangedEvent>
{
    private readonly ReportingDbContext _db;
    private readonly ILogger<StockAlertConsumer> _logger;

    public StockAlertConsumer(ReportingDbContext db, ILogger<StockAlertConsumer> logger)
    { _db = db; _logger = logger; }

    public async Task Consume(ConsumeContext<StockLevelChangedEvent> context)
    {
        var evt = context.Message;
        _db.StockAlerts.Add(new StockAlertRecord
        {
            CatalogItemId = evt.CatalogItemId,
            ProductName = evt.ProductName,
            OldStock = evt.OldStock,
            NewStock = evt.NewStock,
            RestockThreshold = evt.RestockThreshold,
            AlertType = evt.AlertType,
            AlertTimestamp = evt.Timestamp
        });
        await _db.SaveChangesAsync(context.CancellationToken);
        _logger.LogWarning("Stock alert: {Type} for {Product} stock={Stock}", evt.AlertType, evt.ProductName, evt.NewStock);
    }
}
