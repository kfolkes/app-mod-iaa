using CatalogService.Data;
using CatalogService.Models;
using CatalogService.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;

namespace CatalogService.Tests;

public class CatalogServiceTests
{
    private static CatalogDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new CatalogDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task GetCatalogItems_ReturnsPagedResults()
    {
        using var db = CreateInMemoryDb();
        db.CatalogItems.AddRange(
            new CatalogItem { Name = "Item1", Price = 10m, PictureFileName = "1.png" },
            new CatalogItem { Name = "Item2", Price = 20m, PictureFileName = "2.png" },
            new CatalogItem { Name = "Item3", Price = 30m, PictureFileName = "3.png" }
        );
        await db.SaveChangesAsync();

        var logger = Mock.Of<ILogger<CatalogServiceImpl>>();
        var bus = Mock.Of<IPublishEndpoint>();
        var svc = new CatalogServiceImpl(db, bus, logger);

        var result = await svc.GetCatalogItemsPaginatedAsync(2, 0, CancellationToken.None);

        result.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetItemById_ReturnsCorrectItem()
    {
        using var db = CreateInMemoryDb();
        db.CatalogItems.Add(new CatalogItem { Id = 42, Name = "TestItem", Price = 9.99m, PictureFileName = "t.png" });
        await db.SaveChangesAsync();

        var logger = Mock.Of<ILogger<CatalogServiceImpl>>();
        var bus = Mock.Of<IPublishEndpoint>();
        var svc = new CatalogServiceImpl(db, bus, logger);

        var item = await svc.FindCatalogItemAsync(42, CancellationToken.None);

        item.Should().NotBeNull();
        item!.Name.Should().Be("TestItem");
    }

    [Fact]
    public async Task FindCatalogItem_ReturnsNull_WhenNotFound()
    {
        using var db = CreateInMemoryDb();
        var logger = Mock.Of<ILogger<CatalogServiceImpl>>();
        var bus = Mock.Of<IPublishEndpoint>();
        var svc = new CatalogServiceImpl(db, bus, logger);

        var item = await svc.FindCatalogItemAsync(999, CancellationToken.None);

        item.Should().BeNull();
    }
}
