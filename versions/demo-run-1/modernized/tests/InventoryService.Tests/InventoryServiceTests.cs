using InventoryService.Data;
using InventoryService.Models;
using InventoryService.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;

namespace InventoryService.Tests;

public class InventoryServiceTests
{
    private static InventoryDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new InventoryDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task GetStock_ReturnsSingleItem()
    {
        using var db = CreateInMemoryDb();
        db.InventoryItems.Add(new InventoryItem
        {
            CatalogItemId = 1, ProductName = "Widget",
            AvailableStock = 100, RestockThreshold = 10, MaxStockThreshold = 500
        });
        await db.SaveChangesAsync();

        var logger = Mock.Of<ILogger<InventoryServiceImpl>>();
        var bus = Mock.Of<IPublishEndpoint>();
        var svc = new InventoryServiceImpl(db, bus, logger);

        var item = await svc.GetStockAsync(1, CancellationToken.None);

        item.Should().NotBeNull();
        item!.AvailableStock.Should().Be(100);
    }

    [Fact]
    public async Task GetLowStock_FiltersCorrectly()
    {
        using var db = CreateInMemoryDb();
        db.InventoryItems.AddRange(
            new InventoryItem { CatalogItemId = 1, ProductName = "Low", AvailableStock = 5, RestockThreshold = 10, MaxStockThreshold = 500 },
            new InventoryItem { CatalogItemId = 2, ProductName = "High", AvailableStock = 100, RestockThreshold = 10, MaxStockThreshold = 500 }
        );
        await db.SaveChangesAsync();

        var logger = Mock.Of<ILogger<InventoryServiceImpl>>();
        var bus = Mock.Of<IPublishEndpoint>();
        var svc = new InventoryServiceImpl(db, bus, logger);

        var lowStock = await svc.GetLowStockAsync(CancellationToken.None);

        lowStock.Should().ContainSingle(i => i.ProductName == "Low");
    }

    [Fact]
    public async Task UpdateStock_PublishesEvent()
    {
        using var db = CreateInMemoryDb();
        db.InventoryItems.Add(new InventoryItem
        {
            CatalogItemId = 1, ProductName = "Widget",
            AvailableStock = 100, RestockThreshold = 10, MaxStockThreshold = 500
        });
        await db.SaveChangesAsync();

        var logger = Mock.Of<ILogger<InventoryServiceImpl>>();
        var bus = new Mock<IPublishEndpoint>();
        var svc = new InventoryServiceImpl(db, bus.Object, logger);

        await svc.UpdateStockAsync(1, 5, "tester", CancellationToken.None);

        var updated = await db.InventoryItems.FirstAsync(i => i.CatalogItemId == 1);
        updated.AvailableStock.Should().Be(5);
        bus.Verify(b => b.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
