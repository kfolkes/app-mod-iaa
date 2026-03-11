// MIGRATION: Stock management from WebForms inline code → REST API
using InventoryService.Models;
using InventoryService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
        => _inventoryService = inventoryService;

    [HttpGet("{catalogItemId:int}")]
    [Authorize(Policy = "Reader")]
    public async Task<IActionResult> GetStock(int catalogItemId, CancellationToken ct = default)
    {
        var item = await _inventoryService.GetStockAsync(catalogItemId, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet]
    [Authorize(Policy = "Reader")]
    public async Task<IActionResult> GetAllStock(CancellationToken ct = default)
    {
        var items = await _inventoryService.GetAllStockAsync(ct);
        return Ok(items);
    }

    [HttpGet("low-stock")]
    [Authorize(Policy = "InventoryManager")]
    public async Task<IActionResult> GetLowStock(CancellationToken ct = default)
    {
        var items = await _inventoryService.GetLowStockAsync(ct);
        return Ok(items);
    }

    [HttpPut("{catalogItemId:int}/stock")]
    [Authorize(Policy = "InventoryManager")]
    public async Task<IActionResult> UpdateStock(
        int catalogItemId,
        [FromBody] UpdateStockRequest request,
        CancellationToken ct = default)
    {
        var changedBy = User.Identity?.Name ?? "system";
        await _inventoryService.UpdateStockAsync(catalogItemId, request.NewStock, changedBy, ct);
        return NoContent();
    }
}

public record UpdateStockRequest(int NewStock);
