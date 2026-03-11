// MIGRATION: Stock management logic from CatalogService sync → async InventoryService
// MIGRATION: trg_Inventory_StockAlert → StockLevelChanged domain events
using InventoryService.Data;
using InventoryService.Models;
using eShop.Shared.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Services;

public interface IInventoryService
{
    Task<InventoryItem?> GetStockAsync(int catalogItemId, CancellationToken ct = default);
    Task<IReadOnlyList<InventoryItem>> GetAllStockAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InventoryItem>> GetLowStockAsync(CancellationToken ct = default);
    Task UpdateStockAsync(int catalogItemId, int newStock, string changedBy, CancellationToken ct = default);
    Task ProcessReservationAsync(ProcessInventoryReservation command, CancellationToken ct = default);
}

public class InventoryServiceImpl : IInventoryService
{
    private readonly InventoryDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<InventoryServiceImpl> _logger;

    public InventoryServiceImpl(
        InventoryDbContext db,
        IPublishEndpoint publishEndpoint,
        ILogger<InventoryServiceImpl> logger)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task<InventoryItem?> GetStockAsync(int catalogItemId, CancellationToken ct = default)
        => await _db.InventoryItems.AsNoTracking()
            .FirstOrDefaultAsync(i => i.CatalogItemId == catalogItemId, ct);

    public async Task<IReadOnlyList<InventoryItem>> GetAllStockAsync(CancellationToken ct = default)
        => await _db.InventoryItems.AsNoTracking().OrderBy(i => i.ProductName).ToListAsync(ct);

    public async Task<IReadOnlyList<InventoryItem>> GetLowStockAsync(CancellationToken ct = default)
        => await _db.InventoryItems.AsNoTracking()
            .Where(i => i.AvailableStock <= i.RestockThreshold)
            .OrderBy(i => i.AvailableStock)
            .ToListAsync(ct);

    // MIGRATION: replaces trg_Inventory_StockAlert — publishes StockLevelChangedEvent
    public async Task UpdateStockAsync(
        int catalogItemId, int newStock, string changedBy, CancellationToken ct = default)
    {
        var item = await _db.InventoryItems
            .FirstOrDefaultAsync(i => i.CatalogItemId == catalogItemId, ct)
            ?? throw new KeyNotFoundException($"Inventory for catalog item {catalogItemId} not found");

        var oldStock = item.AvailableStock;
        item.AvailableStock = newStock;
        item.LastUpdated = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);

        if (newStock <= item.RestockThreshold)
        {
            var alertType = newStock == 0 ? "OUT_OF_STOCK" : "LOW_STOCK";
            await _publishEndpoint.Publish(new StockLevelChangedEvent
            {
                CatalogItemId = catalogItemId,
                ProductName = item.ProductName,
                OldStock = oldStock,
                NewStock = newStock,
                RestockThreshold = item.RestockThreshold,
                AlertType = alertType
            }, ct);

            _logger.LogWarning("Stock alert: {AlertType} for {Product} — stock={Stock}",
                alertType, item.ProductName, newStock);
        }
    }

    public async Task ProcessReservationAsync(
        ProcessInventoryReservation command, CancellationToken ct = default)
    {
        var item = await _db.InventoryItems
            .FirstOrDefaultAsync(i => i.CatalogItemId == command.CatalogItemId, ct)
            ?? throw new KeyNotFoundException($"Inventory for catalog item {command.CatalogItemId} not found");

        var reservation = new StockReservation
        {
            CatalogItemId = command.CatalogItemId,
            Quantity = command.Quantity,
            RequestedBy = command.RequestedBy
        };

        if (item.AvailableStock >= command.Quantity)
        {
            item.AvailableStock -= command.Quantity;
            reservation.Status = "Confirmed";
            reservation.ProcessedAt = DateTimeOffset.UtcNow;
        }
        else
        {
            reservation.Status = "Rejected";
            reservation.ProcessedAt = DateTimeOffset.UtcNow;
        }

        _db.StockReservations.Add(reservation);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Reservation {Status} for {Qty}x item {Id} by {User}",
            reservation.Status, command.Quantity, command.CatalogItemId, command.RequestedBy);
    }
}
