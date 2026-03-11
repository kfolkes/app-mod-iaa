// MIGRATION: Stock fields extracted from CatalogItem into dedicated Inventory bounded context
namespace InventoryService.Models;

using System.ComponentModel.DataAnnotations;

public class InventoryItem
{
    public int Id { get; set; }
    public int CatalogItemId { get; set; }

    [Required, MaxLength(50)]
    public string ProductName { get; set; } = default!;

    [Range(0, 10000000)]
    public int AvailableStock { get; set; }

    [Range(0, 10000000)]
    public int RestockThreshold { get; set; }

    [Range(0, 10000000)]
    public int MaxStockThreshold { get; set; }

    public bool OnReorder { get; set; }
    public DateTimeOffset LastUpdated { get; set; } = DateTimeOffset.UtcNow;
}

public class StockReservation
{
    public int Id { get; set; }
    public int CatalogItemId { get; set; }
    public int Quantity { get; set; }
    public string RequestedBy { get; set; } = default!;
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ProcessedAt { get; set; }
}

public class StockAlert
{
    public long Id { get; set; }
    public int CatalogItemId { get; set; }
    public string ProductName { get; set; } = default!;
    public int CurrentStock { get; set; }
    public int RestockThreshold { get; set; }
    public string AlertType { get; set; } = default!;
    public DateTimeOffset AlertTimestamp { get; set; } = DateTimeOffset.UtcNow;
}
