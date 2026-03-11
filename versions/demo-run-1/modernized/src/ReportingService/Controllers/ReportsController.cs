// MIGRATION: No reporting API existed → new REST endpoints for audit/price/stock data
using ReportingService.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ReportingService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportingDbContext _db;

    public ReportsController(ReportingDbContext db) => _db = db;

    [HttpGet("audit")]
    [Authorize(Policy = "ReportAdmin")]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int? catalogItemId,
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
    {
        var query = _db.AuditLogs.AsNoTracking().OrderByDescending(a => a.ChangedAt);
        if (catalogItemId.HasValue)
            return Ok(await query.Where(a => a.CatalogItemId == catalogItemId.Value).Take(limit).ToListAsync(ct));
        return Ok(await query.Take(limit).ToListAsync(ct));
    }

    [HttpGet("price-history")]
    [Authorize(Policy = "Reader")]
    public async Task<IActionResult> GetPriceHistory(
        [FromQuery] int? catalogItemId,
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
    {
        var query = _db.PriceHistoryRecords.AsNoTracking().OrderByDescending(p => p.ChangedAt);
        if (catalogItemId.HasValue)
            return Ok(await query.Where(p => p.CatalogItemId == catalogItemId.Value).Take(limit).ToListAsync(ct));
        return Ok(await query.Take(limit).ToListAsync(ct));
    }

    [HttpGet("stock-alerts")]
    [Authorize(Policy = "Reader")]
    public async Task<IActionResult> GetStockAlerts(
        [FromQuery] string? alertType,
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
    {
        var query = _db.StockAlerts.AsNoTracking().OrderByDescending(s => s.AlertTimestamp);
        if (!string.IsNullOrEmpty(alertType))
            return Ok(await query.Where(s => s.AlertType == alertType).Take(limit).ToListAsync(ct));
        return Ok(await query.Take(limit).ToListAsync(ct));
    }
}
