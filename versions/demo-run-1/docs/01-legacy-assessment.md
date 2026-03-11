# Phase 1: Legacy Assessment

**Generated:** 2026-03-10  
**Source:** `legacy/eShopLegacyWebFormsSolution`  
**Tool Chain:** AppCAT v1.0.878 + HVE Core task-researcher + awesome-copilot patterns

---

## Application Profile

| Property | Value |
|---|---|
| **App Name** | eShopLegacyWebForms |
| **Framework** | .NET Framework 4.7.2 |
| **App Type** | ASP.NET WebForms |
| **Build Tool** | MSBuild (legacy-style csproj) |
| **Language** | C# |
| **Visual Studio** | 2017 (v15.0) |
| **Solution** | 1 project, single-tier monolith |
| **Entry Point** | `Global.asax.cs` → `Application_Start` |
| **DI Container** | Autofac 4.9.1 + Autofac.Web 4.0.0 (HTTP module injection) |
| **ORM** | Entity Framework 6.2.0 |
| **Database** | SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) |
| **Logging** | log4net 2.0.10 (file appender) |
| **Telemetry** | Application Insights 2.9.1 (legacy SDK) |
| **JSON Serialization** | Newtonsoft.Json 12.0.1 |
| **Session State** | InProc (Web.config `sessionState mode="InProc"`) |
| **Authentication** | None (no auth/authz configured) |

---

## Code Inventory

### ASPX Pages (WebForms UI)
| Page | Purpose |
|---|---|
| `Default.aspx` | Catalog listing (home page) |
| `About.aspx` | About page |
| `Contact.aspx` | Contact page |
| `Catalog/Create.aspx` | Create new catalog item |
| `Catalog/Edit.aspx` | Edit existing catalog item |
| `Catalog/Delete.aspx` | Delete catalog item |
| `Catalog/Details.aspx` | View catalog item details |

### Service Layer
| Class | Purpose |
|---|---|
| `ICatalogService` | Service interface (7 methods: CRUD + pagination + lookups) |
| `CatalogService` | EF6 implementation with `CatalogDBContext` |
| `CatalogServiceMock` | In-memory mock using `PreconfiguredData` |

### Models
| Class | Properties |
|---|---|
| `CatalogItem` | Id, Name, Description, Price, PictureFileName, PictureUri, CatalogTypeId, CatalogBrandId, AvailableStock, RestockThreshold, MaxStockThreshold, OnReorder |
| `CatalogBrand` | Id, Brand |
| `CatalogType` | Id, Type |

### Infrastructure
| Component | Details |
|---|---|
| `CatalogDBContext` | EF6 DbContext with 3 DbSets, EF model builder config for HiLo sequences |
| `CatalogDBInitializer` | Database seed data initializer |
| `CatalogItemHiLoGenerator` | Custom HiLo sequence-based ID generator |
| `ApplicationModule` | Autofac module registering services/contexts conditionally |
| HiLo Sequence SQL scripts | `dbo.catalog_hilo.Sequence.sql`, `dbo.catalog_brand_hilo.Sequence.sql`, `dbo.catalog_type_hilo.Sequence.sql` |

### SQL Triggers (Hidden Business Logic)
| Trigger | Table | Purpose |
|---|---|---|
| `trg_CatalogItem_AuditLog` | `dbo.Catalog` | Tracks all INSERT/UPDATE/DELETE → `AuditLog` table |
| `trg_Inventory_StockAlert` | `dbo.Catalog` | Fires when stock drops below reorder threshold → `StockAlerts` table |
| `trg_CatalogItem_PriceHistory` | `dbo.Catalog` | Records price changes → `PriceHistory` table |

### Supporting Tables (Created by Triggers)
| Table | Columns |
|---|---|
| `AuditLog` | Id, TableName, RecordId, Action, FieldName, OldValue, NewValue, ChangedBy, ChangedAt |
| `StockAlerts` | Id, CatalogItemId, ItemName, CurrentStock, ReorderThreshold, AlertType, CreatedAt, Processed |
| `PriceHistory` | Id, CatalogItemId, OldPrice, NewPrice, PriceChangePercent, ChangedBy, ChangedAt |

---

## NuGet Dependency Analysis (44 packages)

### Critical Dependencies Requiring Replacement

| Package | Version | Replacement (.NET 10) | Risk |
|---|---|---|---|
| **Newtonsoft.Json** | 12.0.1 | `System.Text.Json` (built-in) | **HIGH CVE** — CVE-2024-21907 (DoS) |
| **EntityFramework** | 6.2.0 | EF Core 10.x | Major migration — API differences |
| **Autofac** | 4.9.1 | Built-in DI (`Microsoft.Extensions.DependencyInjection`) | Drop Autofac entirely |
| **Autofac.Web** | 4.0.0 | Built-in DI | Drop — HTTP module-based injection not supported |
| **log4net** | 2.0.10 | Serilog 4.x | File appender → structured logging |
| **Microsoft.ApplicationInsights** | 2.9.1 | OpenTelemetry → Azure Monitor | Legacy SDK → OTEL standard |
| **Microsoft.ApplicationInsights.Web** | 2.9.1 | OpenTelemetry ASP.NET Core instrumentation | Full replacement |
| **Microsoft.ApplicationInsights.DependencyCollector** | 2.9.1 | OpenTelemetry HTTP client instrumentation | Full replacement |
| **Microsoft.ApplicationInsights.WindowsServer** | 2.9.1 | OpenTelemetry | Drop |
| **Microsoft.ApplicationInsights.PerfCounterCollector** | 2.9.1 | OpenTelemetry metrics | Drop |

### WebForms-Specific Packages (Drop Entirely)
| Package | Version | Reason |
|---|---|---|
| AspNet.ScriptManager.bootstrap | 4.3.1 | WebForms script management — not needed |
| AspNet.ScriptManager.jQuery | 3.3.1 | WebForms script management — not needed |
| Microsoft.AspNet.ScriptManager.MSAjax | 5.0.0 | WebForms AJAX — not needed |
| Microsoft.AspNet.ScriptManager.WebForms | 5.0.0 | WebForms controls — not needed |
| Microsoft.AspNet.FriendlyUrls | 1.0.2 | WebForms URL routing — use ASP.NET Core routing |
| Microsoft.AspNet.FriendlyUrls.Core | 1.0.2 | WebForms URL routing — use ASP.NET Core routing |
| Microsoft.AspNet.Web.Optimization | 1.1.3 | Bundling/minification — use Vite or built-in |
| Microsoft.AspNet.Web.Optimization.WebForms | 1.1.3 | WebForms optimization — drop |
| Microsoft.AspNet.SessionState.SessionStateModule | 1.1.0 | InProc session → distributed cache (Redis) |
| Modernizr | 2.8.3 | Legacy browser detection — not needed |
| jQuery | 3.5.0 | Drop server-side dependency — handle in BFF |
| bootstrap | 4.3.1 | Drop server-side dependency — handle in BFF |
| popper.js | 1.14.3 | Drop server-side dependency — handle in BFF |
| Respond | 1.4.2 | IE polyfill — not needed |

### System Packages (Handled by .NET 10 Runtime)
All `System.*` packages (Buffers, Memory, IO.Pipelines, etc.) are built-in to .NET 10 and will be removed.

---

## AppCAT Assessment Results

| Metric | Value |
|---|---|
| **Total Issues** | 7 |
| **Total Incidents** | 8 |
| **Estimated Story Points** | 24 |
| **Mandatory Issues** | 2 |
| **Optional Issues** | 4 |
| **Potential Issues** | 2 |

### Issue Breakdown

| Rule ID | Category | Severity | Location | Finding |
|---|---|---|---|---|
| **Local.0004** | Local | **Mandatory** | `log4Net.xml` | File appender — cannot write to local disk in cloud |
| **Identity.0002** | Identity | **Mandatory** | `Web.config` | Connection string uses SQL auth — needs Managed Identity |
| **Scale.0001** | Scale | Optional | `csproj` | 83 static content files — need CDN/blob storage strategy |
| **Scale.0002** | Scale | Potential | `Web.config` | InProc session state — not scalable in multi-instance |
| **Connection.0001** | Connection | Potential | `Web.config` | Hardcoded connection string — needs externalization |
| **Database.0003** | Database | Optional | `Web.config` | LocalDB connection — needs Azure-compatible provider |
| **Security.0002** (×2) | Security | Optional | `Web.config` | Sensitive data in appSettings and connectionStrings sections |

### AppCAT Target Compatibility

| Target | Compatible | Effort |
|---|---|---|
| Azure App Service (Windows) | With changes | 24 SP |
| Azure App Service (Linux) | With changes | 24 SP |
| Azure Kubernetes Service | With changes | 24 SP |
| **Azure Container Apps** | **With changes** | **24 SP** |

---

## awesome-copilot Upgrade Pathway

Based on awesome-copilot .NET Framework → .NET 10 migration patterns:

### Priority 1: Project Structure
- Convert legacy-style `.csproj` to SDK-style targeting `net10.0`
- Eliminate `packages.config` → PackageReference format
- Remove all WebForms-specific ProjectTypeGuids

### Priority 2: Startup & DI
- `Global.asax.cs` + Autofac HTTP modules → minimal hosting `Program.cs` with built-in DI
- `Web.config` connection strings → `appsettings.json` + User Secrets
- `Web.config` HTTP modules → middleware pipeline

### Priority 3: Data Access
- EF6 `DbContext` → EF Core 10 with migration support
- Custom HiLo generator → EF Core built-in HiLo sequences
- SQL triggers → domain events via MediatR + MassTransit

### Priority 4: Observability
- log4net → Serilog with structured JSON logging
- Application Insights SDK → OpenTelemetry with Azure Monitor exporter
- Manual activity correlation → built-in distributed tracing

### Priority 5: Security
- No authentication → Microsoft Entra ID with MSAL
- SQL auth connection string → Managed Identity passwordless
- No authorization → RBAC + OPA policy enforcement
- Plaintext config → User Secrets + Azure Key Vault

---

## Risk Summary

| Risk | Severity | Mitigation |
|---|---|---|
| WebForms UI → API+BFF is a complete rewrite | **High** | Use template scaffolding; WebForms had no reusable UI components |
| SQL triggers contain hidden business logic | **High** | Map triggers → domain events; test parity |
| Newtonsoft.Json 12.0.1 CVE-2024-21907 | **High** | Replace with System.Text.Json |
| No existing tests | **Medium** | Create comprehensive test suite during modernization |
| Autofac HTTP module DI pattern | **Medium** | Clean break to built-in DI — simpler |
| InProc session state | **Low** | Replace with Redis distributed cache |

---

## Recommended Next Phase

**→ Phase 2: Security Baseline** — Run CVE check and deep security scan to establish the before-modernization security posture. Key areas: Newtonsoft.Json CVE, plaintext connection strings, no authentication, SQL trigger security implications.
