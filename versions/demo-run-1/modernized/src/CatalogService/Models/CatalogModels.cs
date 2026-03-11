// MIGRATION: Models preserved from legacy eShopLegacyWebForms with minimal changes
// Removed: System.Web dependency, Display attributes (moved to API DTOs)

using System.ComponentModel.DataAnnotations;

namespace CatalogService.Models;

public class CatalogItem
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    [Range(0, 9999999999999999.99)]
    public decimal Price { get; set; }

    [Required]
    public string PictureFileName { get; set; } = "dummy.png";

    public int CatalogTypeId { get; set; }
    public CatalogType CatalogType { get; set; } = default!;

    public int CatalogBrandId { get; set; }
    public CatalogBrand CatalogBrand { get; set; } = default!;

    [Range(0, 10000000)]
    public int AvailableStock { get; set; }

    [Range(0, 10000000)]
    public int RestockThreshold { get; set; }

    [Range(0, 10000000)]
    public int MaxStockThreshold { get; set; }

    public bool OnReorder { get; set; }
}

public class CatalogBrand
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Brand { get; set; } = default!;
}

public class CatalogType
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Type { get; set; } = default!;
}
