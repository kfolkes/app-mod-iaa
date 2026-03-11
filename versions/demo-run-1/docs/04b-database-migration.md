# Phase 4B: Database Migration — SQL Server → PostgreSQL + Domain Events

> **Generated**: Phase 4B of .NET 10 Modernization Pipeline
> **Source**: eShopLegacyWebFormsSolution (.NET Framework 4.7.2, EF6, SQL Server)
> **Target**: net10.0 microservices, EF Core 10, dual-provider (SQL Server + PostgreSQL)

---

## 1. SQL Trigger → Domain Event Migration

The legacy application relied on **3 SQL Server triggers** for data integrity and auditing.
All triggers have been replaced with **in-application domain events** published via MassTransit → Azure Service Bus.

| Legacy SQL Trigger | Domain Event | Publisher | Consumer(s) |
|---|---|---|---|
| `trg_CatalogItem_AuditLog` | `CatalogItemChangedEvent` | CatalogService | ReportingService → `AuditLogConsumer` |
| `trg_CatalogItem_PriceHistory` | `PriceChangedEvent` | CatalogService | ReportingService → `PriceHistoryConsumer` |
| `trg_Inventory_StockAlert` | `StockLevelChangedEvent` | InventoryService | ReportingService → `StockAlertConsumer` |

### Benefits of Event-Driven Approach
- **Decoupled**: Triggers were tightly bound to table schemas; events decouple producers from consumers
- **Observable**: Events flow through Service Bus with dead-letter queues, retry policies, and monitoring
- **Scalable**: Consumers scale independently; new consumers can be added without modifying producers
- **Testable**: Events are plain records that can be unit tested without a database

---

## 2. Database Provider Strategy — Dual Provider

All microservices use a **dual database provider** pattern controlled by configuration:

```json
{
  "DatabaseProvider": "SqlServer",  // or "PostgreSQL"
  "ConnectionStrings": {
    "CatalogDb": "Server=...;Database=eShopCatalog;..."
  }
}
```

```csharp
// Program.cs pattern (all services)
var dbProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
builder.Services.AddDbContext<CatalogDbContext>(options =>
{
    if (dbProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure());
    else
        options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
});
```

### Provider Packages per Service

| Service | SQL Server | PostgreSQL |
|---|---|---|
| CatalogService | `Microsoft.EntityFrameworkCore.SqlServer 10.0.0` | `Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0` |
| InventoryService | Same | Same |
| ReportingService | Same | Same |
| MediaService | N/A (no database — uses Azure Blob Storage) | N/A |

---

## 3. Schema Migration — EF6 → EF Core 10

### Key Schema Changes

| Area | Legacy (EF6) | Modernized (EF Core 10) |
|---|---|---|
| **Primary Keys** | Identity columns | HiLo sequences (`UseHiLo("catalog_hilo")`) |
| **Migrations** | `enable-migrations` / manual SQL | `dotnet ef migrations add` code-first |
| **Connection Strings** | `Web.config` / `connectionStrings` section | User Secrets (dev), Key Vault (prod), `appsettings.json` (fallback) |
| **Retry Logic** | None | `EnableRetryOnFailure()` on both providers |
| **Audit Tables** | Trigger-populated | Event-consumer-populated |

### HiLo Sequence Configuration

```csharp
// CatalogDbContext.OnModelCreating
modelBuilder.HasSequence<int>("catalog_hilo").IncrementsBy(10);
modelBuilder.Entity<CatalogItem>()
    .Property(c => c.Id)
    .UseHiLo("catalog_hilo");
```

**Why HiLo?** Batch-friendly ID generation without round-tripping to the database for every insert. Compatible with both SQL Server and PostgreSQL.

---

## 4. Database Per Service — Bounded Contexts

The monolith's single `eShopLegacy` database has been decomposed into 3 separate databases:

| Database | Service | Primary Tables |
|---|---|---|
| `eShopCatalog` | CatalogService | `CatalogItems`, `CatalogBrands`, `CatalogTypes`, `AuditLogs`, `StockAlerts`, `PriceHistoryRecords` |
| `eShopInventory` | InventoryService | `Inventory`, `StockReservations`, `StockAlerts` |
| `eShopReporting` | ReportingService | `AuditLog`, `PriceHistory`, `StockAlerts` |

### Data Synchronization

Cross-service data consistency is maintained through **eventual consistency** via the Service Bus:
- CatalogService publishes `CatalogItemChangedEvent` → ReportingService stores audit log
- CatalogService publishes `PriceChangedEvent` → ReportingService stores price history
- InventoryService publishes `StockLevelChangedEvent` → ReportingService stores stock alerts

---

## 5. T-SQL → PL/pgSQL Considerations

When targeting PostgreSQL, the following adaptations apply:

| SQL Server Feature | PostgreSQL Equivalent | EF Core Handling |
|---|---|---|
| `IDENTITY` | `SERIAL` / `GENERATED ALWAYS` | Automatic via Npgsql provider |
| `NVARCHAR(MAX)` | `TEXT` | Automatic mapping |
| `DATETIME2` | `TIMESTAMP WITH TIME ZONE` | Mapped via `DateTimeOffset` properties |
| HiLo sequences | Native `SEQUENCE` | `UseHiLo()` works on both providers |
| `TrustServerCertificate` | `SSL Mode=Require` | Connection string only |
| `DECIMAL(18,2)` | `NUMERIC(18,2)` | `.HasColumnType("decimal(18,2)")` in Fluent API |

### PostgreSQL Connection String Example

```
Host=localhost;Port=5432;Database=eShopCatalog;Username=appuser;Password=***;SSL Mode=Require
```

---

## 6. Migration Commands

```bash
# SQL Server (default)
dotnet ef migrations add InitialCreate --project src/CatalogService
dotnet ef database update --project src/CatalogService

# PostgreSQL (override provider)
DatabaseProvider=PostgreSQL dotnet ef migrations add InitialCreate --project src/CatalogService
DatabaseProvider=PostgreSQL dotnet ef database update --project src/CatalogService
```

---

## 7. Connection String Security

| Environment | Strategy |
|---|---|
| **Development** | User Secrets (`dotnet user-secrets set`) |
| **CI/CD** | Pipeline variables (masked) |
| **Production** | Azure Key Vault references + Managed Identity |
| **Legacy (removed)** | `Web.config` plaintext (`SECURITY FIX: eliminated`) |

---

## 8. Health Checks

Each database-backed service registers health checks for its provider:

```csharp
if (dbProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
    healthBuilder.AddNpgSql(connectionString, name: "postgresql");
else
    healthBuilder.AddSqlServer(connectionString, name: "sqlserver");
```

Endpoints: `/healthz` (liveness), `/ready` (readiness).
