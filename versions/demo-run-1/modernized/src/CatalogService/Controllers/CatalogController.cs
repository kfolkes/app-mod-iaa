// =============================================================================
// CatalogController — REST API replacing WebForms code-behind pages
// MIGRATION: Default.aspx.cs, Details.aspx.cs, Edit.aspx.cs, Create.aspx.cs → API endpoints
// SECURITY FIX: Added [Authorize] policies (CatalogReader, CatalogAdmin, OpaAuthorized)
// SECURITY FIX: Input validation via data annotations + model binding
// =============================================================================

using CatalogService.Models;
using CatalogService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    // MIGRATION: Default.aspx ListView + DataPager → paginated GET endpoint
    [HttpGet]
    [Authorize(Policy = "CatalogReader")]
    public async Task<IActionResult> GetItems(
        [FromQuery] int pageSize = 10,
        [FromQuery] int pageIndex = 0,
        CancellationToken ct = default)
    {
        var result = await _catalogService.GetCatalogItemsPaginatedAsync(pageSize, pageIndex, ct);
        return Ok(result);
    }

    // MIGRATION: Details.aspx.cs Show_Item → GET by id
    [HttpGet("{id:int}")]
    [Authorize(Policy = "CatalogReader")]
    public async Task<IActionResult> GetItem(int id, CancellationToken ct = default)
    {
        var item = await _catalogService.FindCatalogItemAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("types")]
    [Authorize(Policy = "CatalogReader")]
    public async Task<IActionResult> GetCatalogTypes(CancellationToken ct = default)
    {
        var types = await _catalogService.GetCatalogTypesAsync(ct);
        return Ok(types);
    }

    [HttpGet("brands")]
    [Authorize(Policy = "CatalogReader")]
    public async Task<IActionResult> GetCatalogBrands(CancellationToken ct = default)
    {
        var brands = await _catalogService.GetCatalogBrandsAsync(ct);
        return Ok(brands);
    }

    // MIGRATION: Create.aspx.cs Save_Click → POST endpoint
    // SECURITY FIX: [Authorize(Policy = "CatalogAdmin")] — only admins can create
    [HttpPost]
    [Authorize(Policy = "CatalogAdmin")]
    public async Task<IActionResult> CreateItem(
        [FromBody] CatalogItem item,
        CancellationToken ct = default)
    {
        var changedBy = User.Identity?.Name ?? "system";
        var created = await _catalogService.CreateCatalogItemAsync(item, changedBy, ct);
        return CreatedAtAction(nameof(GetItem), new { id = created.Id }, created);
    }

    // MIGRATION: Edit.aspx.cs Save_Click → PUT endpoint
    // SECURITY FIX: [Authorize(Policy = "CatalogAdmin")] — only admins can update
    [HttpPut("{id:int}")]
    [Authorize(Policy = "CatalogAdmin")]
    public async Task<IActionResult> UpdateItem(
        int id,
        [FromBody] CatalogItem item,
        CancellationToken ct = default)
    {
        if (id != item.Id)
            return BadRequest("Route ID does not match body ID");

        var changedBy = User.Identity?.Name ?? "system";
        await _catalogService.UpdateCatalogItemAsync(item, changedBy, ct);
        return NoContent();
    }

    // MIGRATION: Delete.aspx.cs Confirm_Click → DELETE endpoint
    // SECURITY FIX: [Authorize(Policy = "OpaAuthorized")] — OPA policy check for deletes
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "OpaAuthorized")]
    public async Task<IActionResult> DeleteItem(int id, CancellationToken ct = default)
    {
        var changedBy = User.Identity?.Name ?? "system";
        await _catalogService.RemoveCatalogItemAsync(id, changedBy, ct);
        return NoContent();
    }
}
