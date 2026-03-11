# Phase 3: Modernization Plan

**Generated:** 2026-03-10  
**Source:** `legacy/eShopLegacyWebFormsSolution` (.NET Framework 4.7.2)  
**Target:** `net10.0` — 4-track microservice + BFF architecture  
**Tool Chain:** HVE Core task-planner + awesome-copilot patterns + dotnet-upgrade tool + AppCAT findings

---

## Plan Summary

| Dimension | Value |
|---|---|
| **Source** | .NET Framework 4.7.2, ASP.NET WebForms, EF6, Autofac, log4net |
| **Target** | .NET 10 microservices + Kotlin BFF + React BFF + .NET Aspire |
| **Total Steps** | 18 (across 4 tracks) |
| **Estimated Story Points** | 24 (AppCAT) + ~80 (decomposition + BFF) = ~104 |
| **Security Fixes Mapped** | 23 CVEs resolved, 6 code findings resolved, 5 config findings resolved |

---

## Track Overview

| Track | Scope | Steps | Dependencies |
|---|---|---|---|
| **A** | SQL Server → PostgreSQL + Triggers → Domain Events | Steps 1-4 | None (can start immediately) |
| **B** | WebForms → .NET 10 Microservices | Steps 5-12 | Track A (schema ready) |
| **C** | Kotlin BFF (Ktor 3.x) | Steps 13-15 | Track B (microservices running) |
| **D** | React BFF (Next.js 15) | Steps 16-18 | Track B (microservices running) |

---

## awesome-copilot Patterns Applied

The following awesome-copilot .NET upgrade patterns are used in this plan:

| Pattern ID | Pattern Name | Applied In |
|---|---|---|
| **AC-001** | SDK-style csproj conversion | Step 5 |
| **AC-002** | Global.asax → Program.cs minimal hosting | Step 6 |
| **AC-003** | Web.config → appsettings.json + User Secrets | Step 7 |
| **AC-004** | Autofac → built-in DI | Step 6 |
| **AC-005** | EF6 → EF Core migration with HiLo sequences | Step 8 |
| **AC-006** | log4net → Serilog structured logging | Step 9 |
| **AC-007** | Application Insights → OpenTelemetry | Step 9 |
| **AC-008** | Newtonsoft.Json → System.Text.Json | Step 7 |
| **AC-009** | SQL auth → Managed Identity passwordless | Step 3 |
| **AC-010** | No auth → Entra ID + MSAL | Step 10 |

## dotnet-upgrade Tool Recommendations Applied

| Recommendation | Applied In |
|---|---|
| Replace `packages.config` with PackageReference | Step 5 |
| Remove WebForms ProjectTypeGuids | Step 5 |
| Update all System.* packages to .NET 10 built-in | Step 5 |
| Replace `HttpContext.Current` usage with DI-injected `IHttpContextAccessor` | Step 6 |
| Replace `ConfigurationManager` with `IConfiguration` | Step 7 |
| Replace `Thread.CurrentPrincipal` with `HttpContext.User` | Step 10 |
| Convert sync EF6 calls to async EF Core with CancellationToken | Step 8 |

---

## Step-by-Step Migration Sequence

### Track A — Database Migration (SQL Server → PostgreSQL)

#### Step 1: Schema Inventory & Baseline

**Duration:** 0.5 day  
**Security fixes:** None (preparation step)

1. Connect to SQL Server LocalDB via MSSQL Extension tools.
2. Export full schema: `dbo.Catalog`, `dbo.CatalogBrand`, `dbo.CatalogType`, `dbo.AuditLog`, `dbo.StockAlerts`, `dbo.PriceHistory`.
3. Document HiLo sequences: `catalog_hilo`, `catalog_brand_hilo`, `catalog_type_hilo`.
4. Document all 3 triggers with full T-SQL source.

**Validation:** Schema inventory matches Phase 1 assessment.

---

#### Step 2: Trigger → Domain Event Mapping

**Duration:** 1 day  
**Security fixes:** A3 (triggers bypass app security → domain events enforce auth)

Map each SQL trigger to a .NET domain event + MassTransit consumer:

| SQL Trigger | Domain Event | Consumer | Event Bus |
|---|---|---|---|
| `trg_CatalogItem_AuditLog` | `CatalogItemChangedEvent` | `AuditLogConsumer` | Service Bus |
| `trg_Inventory_StockAlert` | `StockLevelChangedEvent` | `StockAlertConsumer` | Event Hubs |
| `trg_CatalogItem_PriceHistory` | `PriceChangedEvent` | `PriceHistoryConsumer` | Service Bus |

Design the `DomainEventPublisher` pattern:
- Events published after `SaveChangesAsync()` succeeds
- Events carry full before/after state (matching trigger column tracking)
- Consumers write to the same audit/alert/history tables
- All consumers require authenticated context (unlike triggers)

**Validation:** Mapping covers 100% of trigger logic.

---

#### Step 3: PostgreSQL Schema & Dual-Provider Setup

**Duration:** 1 day  
**Security fixes:** C1 (SQL auth → Managed Identity), Identity.0002 (AppCAT)

1. Translate T-SQL DDL to PostgreSQL DDL:
   - `IDENTITY` → `GENERATED ALWAYS AS IDENTITY`
   - `NVARCHAR(MAX)` → `TEXT`
   - `DECIMAL(18,2)` → `NUMERIC(18,2)`
   - `DATETIME2` → `TIMESTAMPTZ`
   - `BIT` → `BOOLEAN`
   - `SESSION_CONTEXT()` → `current_setting()`
2. Create EF Core dual-provider configuration:
   ```csharp
   // Program.cs
   var dbProvider = builder.Configuration["DatabaseProvider"];
   if (dbProvider == "PostgreSQL")
       builder.Services.AddDbContext<CatalogDbContext>(o => o.UseNpgsql(connStr));
   else
       builder.Services.AddDbContext<CatalogDbContext>(o => o.UseSqlServer(connStr));
   ```
3. Configure `appsettings.PostgreSQL.json` with Azure PG Flexible Server + Entra ID passwordless auth.
4. Generate pgLoader configuration for data migration.

**Validation:** EF Core migrations generate identical schema on both providers.

---

#### Step 4: Migration Verification

**Duration:** 0.5 day  
**Security fixes:** None (verification step)

Three-layer verification:
1. **MSSQL Extension baseline** — row counts and sample data match.
2. **EF Core migration DDL comparison** — schema diff between SQL Server and PostgreSQL.
3. **Unit tests** — all CRUD operations pass on both providers.

**Validation:** Zero data loss, zero schema drift.

---

### Track B — .NET 10 Microservice Decomposition

#### Step 5: SDK-Style Project Conversion

**Duration:** 0.5 day  
**Security fixes:** None (structural change)  
**awesome-copilot patterns:** AC-001 (SDK csproj), dotnet-upgrade (PackageReference)

1. Create 4 SDK-style `.csproj` files targeting `net10.0`:
   - `src/CatalogService/CatalogService.csproj`
   - `src/InventoryService/InventoryService.csproj`
   - `src/MediaService/MediaService.csproj`
   - `src/ReportingService/ReportingService.csproj`
2. Replace `packages.config` with `<PackageReference>` entries.
3. Remove all WebForms `ProjectTypeGuids`.
4. Remove all dropped packages (44 legacy → ~15 modern).
5. Add new packages per service:
   - `Microsoft.EntityFrameworkCore.SqlServer` / `Npgsql.EntityFrameworkCore.PostgreSQL`
   - `Serilog.AspNetCore`
   - `MassTransit.Azure.ServiceBus.Core` / `MassTransit.WebJobs.EventHubs`
   - `OpenTelemetry.Extensions.Hosting`
   - `Microsoft.Identity.Web`

**Validation:** `dotnet restore` succeeds for all 4 projects.

---

#### Step 6: Startup & DI Modernization

**Duration:** 1 day  
**Security fixes:** Finding 4 (Autofac HTTP module injection)  
**awesome-copilot patterns:** AC-002 (Program.cs), AC-004 (built-in DI)

For each microservice, create minimal hosting `Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);

// MIGRATION: Autofac HTTP modules → built-in DI (constructor injection only)
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddDbContext<CatalogDbContext>(options => ...);

// SECURITY FIX: Add Entra ID authentication (was: no auth)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration);

// MIGRATION: log4net → Serilog (Step 9 completes this)
builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

Replace Autofac `ApplicationModule` registrations with built-in DI:
- `IContainerProviderAccessor` → constructor injection
- `PropertyInjectionModule` → removed (explicit constructor injection only)
- `ContainerDisposalModule` → removed (built-in DI handles disposal)

**Validation:** Services resolve correctly via built-in DI.

---

#### Step 7: Configuration Migration

**Duration:** 0.5 day  
**Security fixes:** Finding 1 (plaintext connection string), C4 (debug compilation), Security.0002 (AppCAT)  
**awesome-copilot patterns:** AC-003 (appsettings.json), AC-008 (System.Text.Json)

1. Migrate `Web.config` sections to `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "CatalogDb": "..."
     },
     "DatabaseProvider": "SqlServer",
     "Serilog": { ... },
     "OpenTelemetry": { ... }
   }
   ```
2. Move connection strings to User Secrets (dev) and Managed Identity (prod).
3. Replace all `Newtonsoft.Json` usage with `System.Text.Json`:
   - `JsonConvert.SerializeObject()` → `JsonSerializer.Serialize()`
   - `JsonConvert.DeserializeObject<T>()` → `JsonSerializer.Deserialize<T>()`
   - Custom converters → `System.Text.Json` `JsonConverter<T>`
4. Remove `debug="true"` compilation setting.

**Validation:** No plaintext secrets in config files; `System.Text.Json` handles all serialization.

---

#### Step 8: EF Core Migration

**Duration:** 1.5 days  
**Security fixes:** Finding 5 (SQL triggers bypass app security)  
**awesome-copilot patterns:** AC-005 (EF Core + HiLo)

1. Convert `CatalogDBContext` (EF6) → `CatalogDbContext` (EF Core 10):
   - `DbSet<CatalogItem>` → same (API compatible)
   - `OnModelCreating` fluent API → EF Core equivalents
   - Custom `CatalogItemHiLoGenerator` → EF Core built-in HiLo:
     ```csharp
     modelBuilder.Entity<CatalogItem>()
         .Property(c => c.Id)
         .UseHiLo("catalog_hilo");
     ```
2. Convert all sync EF6 calls to async EF Core with `CancellationToken`:
   - `db.CatalogItems.ToList()` → `await db.CatalogItems.ToListAsync(ct)`
   - `db.SaveChanges()` → `await db.SaveChangesAsync(ct)`
3. Implement `DomainEventPublisher` to fire events after `SaveChangesAsync()`:
   - Replaces `trg_CatalogItem_AuditLog` → publish `CatalogItemChangedEvent`
   - Replaces `trg_Inventory_StockAlert` → publish `StockLevelChangedEvent`
   - Replaces `trg_CatalogItem_PriceHistory` → publish `PriceChangedEvent`
4. Add EF Core migrations: `dotnet ef migrations add InitialCreate`.

**Validation:** All CRUD operations work async; domain events fire correctly; HiLo sequences produce unique IDs.

---

#### Step 9: Observability Stack

**Duration:** 0.5 day  
**Security fixes:** A4 (no observability), Local.0004 (AppCAT file appender)  
**awesome-copilot patterns:** AC-006 (Serilog), AC-007 (OpenTelemetry)

1. Replace log4net with Serilog:
   ```csharp
   builder.Host.UseSerilog((ctx, cfg) => cfg
       .ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext()
       .WriteTo.Console(new JsonFormatter())
       .WriteTo.AzureAnalyticsWorkspace(workspaceId, authKey));
   ```
2. Replace Application Insights SDK with OpenTelemetry:
   ```csharp
   builder.Services.AddOpenTelemetry()
       .WithTracing(t => t
           .AddAspNetCoreInstrumentation()
           .AddHttpClientInstrumentation()
           .AddEntityFrameworkCoreInstrumentation()
           .AddAzureMonitorTraceExporter())
       .WithMetrics(m => m
           .AddAspNetCoreInstrumentation()
           .AddAzureMonitorMetricExporter());
   ```
3. Add structured logging with correlation IDs across services.
4. Add health checks: `/healthz` (liveness), `/ready` (readiness with DB check).

**Validation:** Structured JSON logs appear; traces correlate across services; health endpoints respond.

---

#### Step 10: Authentication & Authorization

**Duration:** 1.5 days  
**Security fixes:** Finding 2 (no auth — CRITICAL), Finding 6 (no CSRF)  
**awesome-copilot patterns:** AC-010 (Entra ID + MSAL)

1. Add Microsoft Entra ID authentication:
   ```csharp
   builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
   ```
2. Implement 3-layer RBAC+OPA per `.github/rules/opa-rbac-rules.md`:
   - **Layer 1:** Azure RBAC (subscription-level resource access)
   - **Layer 2:** ASP.NET Core authorization policies:
     ```csharp
     builder.Services.AddAuthorizationBuilder()
         .AddPolicy("CatalogAdmin", p => p.RequireRole("CatalogAdmin"))
         .AddPolicy("InventoryManager", p => p.RequireRole("InventoryManager"))
         .AddPolicy("Reader", p => p.RequireRole("Reader"))
         .AddPolicy("SystemService", p => p.RequireRole("SystemService"));
     ```
   - **Layer 3:** OPA sidecar with Rego policies for fine-grained brand-scoped access
3. Add anti-forgery middleware (replaces missing CSRF protection).
4. Configure CORS policies per BFF origin.

**Validation:** Unauthenticated requests return 401; unauthorized requests return 403; OPA evaluates correctly.

---

#### Step 11: Event-Driven Communication

**Duration:** 1 day  
**Security fixes:** A2 (no service isolation)

Wire MassTransit for event-driven communication:

| Event | Bus | Producer | Consumer |
|---|---|---|---|
| `CatalogItemChangedEvent` | Service Bus | Catalog Service | Reporting Service (AuditLogConsumer) |
| `StockLevelChangedEvent` | Event Hubs | Catalog Service | Inventory Service (StockAlertConsumer) |
| `PriceChangedEvent` | Service Bus | Catalog Service | Reporting Service (PriceHistoryConsumer) |
| `ProcessInventoryReservation` | Service Bus | Inventory Service | Catalog Service |
| `GenerateReport` | Service Bus | Any | Reporting Service |

Configuration:
```csharp
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<AuditLogConsumer>();
    x.UsingAzureServiceBus((ctx, cfg) =>
    {
        cfg.Host(builder.Configuration["ServiceBus:ConnectionString"]);
        cfg.ConfigureEndpoints(ctx);
    });
});
```

**Validation:** Events publish and consume correctly; dead-letter queue configured for failures.

---

#### Step 12: Security Hardening

**Duration:** 0.5 day  
**Security fixes:** C1-C5 (all configuration findings), Finding 3 (InProc session)

1. Force HTTPS + HSTS:
   ```csharp
   app.UseHttpsRedirection();
   app.UseHsts();
   ```
2. Add security headers middleware:
   ```csharp
   app.Use(async (ctx, next) =>
   {
       ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'";
       ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
       ctx.Response.Headers["X-Frame-Options"] = "DENY";
       await next();
   });
   ```
3. Replace InProc session with Redis distributed cache:
   ```csharp
   builder.Services.AddStackExchangeRedisCache(o =>
       o.Configuration = builder.Configuration["Redis:ConnectionString"]);
   ```
4. Add rate limiting middleware.
5. Remove machine name from session/response headers.

**Validation:** Security headers present in all responses; no session state leakage.

---

### Track C — Kotlin BFF (Ktor 3.x)

#### Step 13: Scaffold Kotlin BFF

**Duration:** 1 day  
**Security fixes:** None (new codebase built secure-by-default)

1. Scaffold from `templates/kotlin-bff-template/`.
2. Configure Ktor 3.x with Kotlin 2.0, JDK 21.
3. Wire gRPC clients to Catalog Service and Inventory Service.
4. Implement BFF aggregation routes:
   - `GET /api/v1/catalog` — product list + inventory counts
   - `GET /api/v1/catalog/{id}` — product detail + stock level
   - `GET /api/v1/inventory/{id}` — real-time stock with circuit breaker
   - `GET /health` — composite health check

**Validation:** Routes respond with aggregated data from downstream services.

---

#### Step 14: Kotlin BFF Security & Resilience

**Duration:** 0.5 day  
**Security fixes:** Extends Finding 2 resolution to BFF layer

1. Integrate MSAL4J for Entra ID Bearer token validation.
2. Implement on-behalf-of (OBO) flow for downstream service calls.
3. Configure Resilience4j circuit breakers per downstream service:
   - Failure threshold: 50% over 10 calls
   - Wait duration: 30 seconds
   - Fallback: cached response or graceful degradation
4. Add OpenTelemetry SDK for distributed tracing.

**Validation:** Auth tokens validated; circuit breakers trip under load; traces correlate with .NET services.

---

#### Step 15: Kotlin BFF Build & Docker

**Duration:** 0.5 day  

1. `./gradlew build` — compiles + runs unit tests.
2. Build Docker image with multi-stage Dockerfile (JDK 21 slim).
3. Verify container runs and responds on port 8080.

**Validation:** Build green, container healthy.

---

### Track D — React BFF (Next.js 15)

#### Step 16: Scaffold React BFF

**Duration:** 1 day  
**Security fixes:** jQuery/Bootstrap XSS CVEs (20 CVEs eliminated by removing jQuery/Bootstrap)

1. Scaffold from `templates/react-bff-template/`.
2. Configure Next.js 15 with React 19, TypeScript strict mode.
3. Implement Server Components as BFF data fetching layer:
   - `app/catalog/page.tsx` — server-side catalog listing with ISR (60s revalidation)
   - `app/catalog/[id]/page.tsx` — product detail with parallel data fetch
   - `app/inventory/page.tsx` — inventory dashboard
4. Implement API Route aggregation:
   - `app/api/catalog/route.ts` — aggregates Catalog + Inventory data
   - `app/api/health/route.ts` — composite health check

**Validation:** Pages render with server-fetched data; API routes aggregate correctly.

---

#### Step 17: React BFF Security & Styling

**Duration:** 0.5 day  
**Security fixes:** Extends Finding 2 resolution to React BFF

1. Integrate MSAL.js v2 with `sessionStorage` token cache via `msal-provider.tsx`.
2. Configure CSP + security headers in `next.config.mjs`:
   ```js
   headers: [
     { key: 'Content-Security-Policy', value: "default-src 'self'" },
     { key: 'X-Content-Type-Options', value: 'nosniff' },
     { key: 'X-Frame-Options', value: 'DENY' }
   ]
   ```
3. Style with Tailwind CSS (zero XSS attack surface — no inline JS evaluation).
4. Configure `globals.css` design tokens for branding.

**Validation:** Auth flow works end-to-end; CSP headers present; responsive layout renders.

---

#### Step 18: React BFF Build & Docker

**Duration:** 0.5 day  

1. `npm run build` — compiles Next.js production build.
2. `npm test` — runs component and integration tests.
3. Build Docker image with multi-stage Dockerfile (Node 22 alpine).
4. Verify container runs and responds on port 3000.

**Validation:** Build green, container healthy.

---

## Security Fix Cross-Reference

Every security finding from Phase 2 is mapped to a resolution step:

| Phase 2 Finding | Severity | Resolution Step | Track |
|---|---|---|---|
| log4net CRITICAL RCE | Critical | Step 9 (Serilog replacement) | B |
| No authentication | Critical | Step 10 (Entra ID + MSAL) | B |
| Newtonsoft.Json HIGH DoS | High | Step 7 (System.Text.Json) | B |
| jQuery 9 XSS CVEs | Medium | Step 16 (React replaces jQuery) | D |
| Bootstrap 11 XSS CVEs | Medium | Step 16 (Tailwind replaces Bootstrap) | D |
| Plaintext connection string | High | Step 7 (User Secrets + MI) | B |
| SQL triggers bypass app security | High | Step 2 + Step 8 (domain events) | A + B |
| InProc session leaks | Medium | Step 12 (Redis distributed cache) | B |
| Autofac HTTP module injection | Medium | Step 6 (built-in DI) | B |
| No CSRF protection | Medium | Step 10 (anti-forgery middleware) | B |
| No HTTPS enforcement | Medium | Step 12 (HTTPS + HSTS) | B |
| No CSP header | Medium | Step 12 + Step 17 (CSP headers) | B + D |
| No X-Content-Type-Options | Low | Step 12 (nosniff header) | B |
| Debug compilation enabled | Low | Step 7 (removed) | B |
| No rate limiting | Medium | Step 12 (rate limiting middleware) | B |
| No observability | Medium | Step 9 (OpenTelemetry) | B |
| No service isolation | Medium | Step 11 (microservice decomposition) | B |

---

## Risk Mitigation Checkpoints

| Checkpoint | After Step | Criteria | Fallback |
|---|---|---|---|
| **DB Schema** | Step 4 | Both providers produce identical schema | Fix EF Core model configuration |
| **Build Green** | Step 5 | All 4 services `dotnet restore` succeeds | Fix PackageReference versions |
| **DI Working** | Step 6 | All services resolve dependencies | Add missing registrations |
| **Auth Working** | Step 10 | 401/403 responses for unauth/unauthorized | Check Entra ID app registration |
| **Events Flowing** | Step 11 | All domain events publish and consume | Check MassTransit config + connection strings |
| **BFF Connected** | Steps 15, 18 | BFFs aggregate data from microservices | Check gRPC/REST endpoint URLs |
| **Security Clean** | Phase 5 | Zero critical CVEs across all tracks | Patch remaining vulnerabilities |

---

## .NET Aspire Orchestration

All services are orchestrated via `templates/aspire-orchestrator-template/`:

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("catalogdb");
var redis = builder.AddRedis("cache");
var serviceBus = builder.AddAzureServiceBus("messaging");

var catalogService = builder.AddProject<Projects.CatalogService>("catalog")
    .WithReference(postgres)
    .WithReference(redis)
    .WithReference(serviceBus);

var inventoryService = builder.AddProject<Projects.InventoryService>("inventory")
    .WithReference(postgres)
    .WithReference(serviceBus);

var kotlinBff = builder.AddContainer("kotlin-bff", "eshop/kotlin-bff")
    .WithReference(catalogService)
    .WithReference(inventoryService);

var reactBff = builder.AddNpmApp("react-bff", "../react-bff")
    .WithReference(catalogService)
    .WithReference(inventoryService);

builder.Build().Run();
```

---

## Recommended Next Phase

**→ Phase 4 (Track B): .NET 10 Implementation** — Execute Steps 5-12 to produce the modernized microservice codebase. Build and validate each service incrementally.
