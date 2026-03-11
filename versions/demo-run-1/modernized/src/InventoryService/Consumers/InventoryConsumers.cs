// MIGRATION: ProcessInventoryReservation command consumer (was: inline WebForms logic)
using InventoryService.Services;
using eShop.Shared.Events;
using MassTransit;

namespace InventoryService.Consumers;

public class ReservationConsumer : IConsumer<ProcessInventoryReservation>
{
    private readonly IInventoryService _inventoryService;
    private readonly ILogger<ReservationConsumer> _logger;

    public ReservationConsumer(IInventoryService inventoryService, ILogger<ReservationConsumer> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProcessInventoryReservation> context)
    {
        var cmd = context.Message;
        _logger.LogInformation("Processing reservation: {Qty}x item {Id}", cmd.Quantity, cmd.CatalogItemId);
        await _inventoryService.ProcessReservationAsync(cmd, context.CancellationToken);
    }
}
