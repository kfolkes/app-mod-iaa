# App Modernization Demo Script — Live Customer Walkthrough

## Demo Overview

| Field | Value |
|---|---|
| **Title** | End-to-End .NET Application Modernization: WebForms → Microservices with BFF, Event-Driven Architecture & .NET Aspire |
| **Duration** | 2.5 hours (~150 min) |
| **Demo Lead** | Krystal Folkes (all tracks) |
| **Audience** | Technical leads, architects, engineering managers |
| **Tools** | VS Code, GitHub Copilot, HVE Core (RPI), AppMod-Dotnet (AppCAT + CVE + build + test), sec-check, awesome-copilot patterns, dotnet-upgrade tool, MSSQL Extension, PostgreSQL Extension, pgLoader, .NET 10 SDK, JDK 21 + Gradle, Node.js 22 |
| **Legacy App** | eShopModernizing (.NET Framework 4.7.2, ASP.NET **WebForms**, EF6, Autofac, log4net, SQL Server triggers) |
| **Target** | .NET 10 microservices, .NET Aspire orchestration, Kotlin BFF (Ktor), React BFF (Next.js 15), RBAC + OPA, Azure Event Hubs + Service Bus, OpenTelemetry → Azure Monitor, dual DB (SQL Server + PostgreSQL) |
| **Key Differentiator** | One skill + one agent + boilerplate templates = repeatable modernization across 4 technology tracks |

### Four Demo Tracks

| Track | Scope | Key Deliverable |
|---|---|---|
| **A — Database** | SQL Server monolith → Domain-level PostgreSQL + DB triggers → .NET 10 code | Triggers.sql → EF Core interceptors + domain events |
| **B — .NET Modernization** | WebForms .NET 4.7.2 → .NET 10 microservices with Event Hubs, RBAC+OPA, AppInsights, .NET Aspire | Full microservice architecture with observability |
| **C — Kotlin BFF** | Non-existent → Kotlin BFF (Ktor 3.x) with circuit breakers, coroutines, MSAL | New BFF aggregation layer for mobile/partner APIs |
| **D — React BFF** | Non-existent → React BFF (Next.js 15, React 19 Server Components) | New BFF for web frontend with SSR + ISR |

---

## Pre-Demo Checklist

### Core Infrastructure
- [ ] VS Code open with workspace `sbux-appmod-demo` (or new repo `kfolkes/krystal-iaa-demo`)
- [ ] HVE Core extension installed (`task-researcher`, `task-planner`, `rpi-agent` visible in agent list)
- [ ] AppMod-Dotnet tools available: `appmod-dotnet-install-appcat`, `appmod-dotnet-run-assessment`, `appmod-dotnet-build-project`, `appmod-dotnet-cve-check`, `appmod-dotnet-run-test`
- [ ] Custom agent visible: `.github/agents/appmodernization-dotnet.agent.md`
- [ ] Customer skill visible: `.github/skills/dotnet10-modernization-customer/SKILL.md`
- [ ] One-click replay prompt: `.github/prompts/dotnet10.modernize.agent-upgrades-v1.prompt.md`
- [ ] sec-check visible in workspace
- [ ] Pre-generated backup docs in `docs/` folder (safety net)
- [ ] `versions/agent-upgrades-v1/` folder reset and ready (run `.\versions\agent-upgrades-v1\run-replay.ps1`)
- [ ] Clean VS Code theme, no distracting extensions

### Track A — Database
- [ ] SQL Server LocalDB available (for live DB demos)
- [ ] MSSQL Extension installed in VS Code (for source DB inspection)
- [ ] PostgreSQL Extension installed in VS Code (for target DB validation)
- [ ] pgLoader installed (optional — for live data migration demo)
- [ ] `Triggers.sql` exists at `legacy/eShopLegacyWebFormsSolution/src/eShopLegacyWebForms/Models/Infrastructure/Triggers.sql`

### Track B — .NET Modernization
- [ ] .NET 10 SDK installed (`dotnet --version` → 10.x)
- [ ] NuGet online source configured (`nuget.org`) for live build/test
- [ ] `.github/rules/microservice-rules.md` exists
- [ ] `.github/rules/opa-rbac-rules.md` exists
- [ ] `templates/dotnet-microservice-template/` exists
- [ ] `templates/aspire-orchestrator-template/` exists

### Track C — Kotlin BFF
- [ ] JDK 21 installed (`java --version` → 21.x)
- [ ] Gradle 8.x installed or use wrapper (`./gradlew`)
- [ ] `.github/rules/kotlin-bff-rules.md` exists
- [ ] `.github/rules/bff-rules.md` exists
- [ ] `templates/kotlin-bff-template/` exists with all source files

### Track D — React BFF
- [ ] Node.js 22 installed (`node --version` → 22.x)
- [ ] npm available
- [ ] `.github/rules/react-bff-rules.md` exists
- [ ] `templates/react-bff-template/` exists with all source files

---

## Opening — Set the Scene (5 min)

### Narration:

> *"Today I'm going to show you a complete application modernization journey across FOUR technology tracks. We start with a legacy .NET Framework 4.7.2 WebForms app with SQL Server triggers and stored procedures — and we end with a microservice architecture running .NET 10, a Kotlin BFF, a React BFF, RBAC with OPA policy enforcement, Azure Event Hubs, and .NET Aspire orchestrating it all."*

> *"What makes this different: I have ONE skill file, ONE agent, rules files for each technology track, and boilerplate templates that let your team scaffold new services in minutes. Every phase produces auditable evidence documents. The orchestration lives in .github; the results live in a versioned output folder."*

### Show the workspace:

1. **File Explorer** — show the top-level folders:
   - `legacy/` — the .NET Framework app we're modernizing (WebForms + MVC variants)
   - `hve-core/` — RPI methodology framework
   - `sec-check/` — security scanner
   - `templates/` — **NEW** boilerplate templates (microservice, Kotlin BFF, React BFF, Aspire)
   - `.github/rules/` — **NEW** architecture rules (BFF, Kotlin, React, microservice, OPA+RBAC)
   - `.github/` — agents, skills, prompts (all orchestration)
   - `versions/agent-upgrades-v1/` — where this run's output goes (clean, empty)

2. **Open the legacy WebForms app:**
   - Navigate to `legacy/eShopLegacyWebFormsSolution/src/eShopLegacyWebForms/`
   - Point out `Global.asax.cs`, `Web.config`, `packages.config`
   - *"This is what many enterprise apps look like — .NET Framework 4.7.2, ASP.NET WebForms, Autofac DI wired through HTTP modules, Entity Framework 6, log4net, AppInsights 2.x, and 44 NuGet packages."*
   - Open `Catalog/Default.aspx` — *"WebForms pages. Code-behind. Data-binding. The full legacy stack."*

3. **Show the SQL triggers** (Track A preview):
   - Open `legacy/eShopLegacyWebFormsSolution/src/eShopLegacyWebForms/Models/Infrastructure/Triggers.sql`
   - *"Three SQL triggers doing audit logging, stock alerts, and price history tracking. Business logic buried in the database — we're going to extract ALL of this into .NET 10 domain events."*

4. **Show the four technology templates** (30-second flyby):
   - `templates/dotnet-microservice-template/` — *".NET 10 microservice boilerplate with dual DB, OPA, Event Hubs"*
   - `templates/kotlin-bff-template/` — *"Ktor 3.x with circuit breakers and coroutines"*
   - `templates/react-bff-template/` — *"Next.js 15 with React Server Components as the BFF layer"*
   - `templates/aspire-orchestrator-template/` — *".NET Aspire AppHost that wires everything together"*

5. **Show the rules files:**
   - `.github/rules/bff-rules.md` — *"Cross-cutting BFF standards"*
   - `.github/rules/microservice-rules.md` — *"DDD bounded contexts, event-driven patterns"*
   - `.github/rules/opa-rbac-rules.md` — *"Three-layer authorization: Azure RBAC → ASP.NET policies → OPA sidecar"*

### Key Demo Moment:
> *"Four tracks, one workspace, reusable everything. Let's start."*

---

## Phase 0: One-Click Bootstrap (5 min)

### Narration:

> *"I'm going to kick off the core modernization assessment with a single prompt. It installs assessment tooling, detects the source framework version, and begins generating evidence docs."*

### Live Actions:

1. **Open Copilot Chat** (`Ctrl+Alt+I`)

2. **Run the one-click replay prompt:**
   ```
   /dotnet10.modernize.agent-upgrades-v1 legacy/eShopLegacyWebFormsSolution
   ```

3. **While it starts, narrate the flow:**
   > *"Behind the scenes, the agent reads the skill file, installs AppCAT if needed, then auto-detects the source .NET version from the project files — we never hardcode it. It targets net10.0 and runs phases 1 through 8."*

4. **Show AppCAT install confirmation:**
   > *"AppCAT 1.0.878 — the .NET compatibility assessment tool — just installed automatically."*

5. **Fallback:** If the prompt doesn't trigger, select the `appmodernization-dotnet` agent directly and paste the skill instructions manually.

### Key Demo Moment:
> *"This is reusable. Same prompt, same skill, same agent — works on any .NET Framework codebase, any starting version. WebForms, MVC, Web API — it detects and adapts."*

---

## Phase 1: Legacy Assessment (10 min)

### Narration:

> *"Phase 1 combines three sources: HVE Core's task-researcher gives qualitative depth, AppCAT gives objective compatibility telemetry, and awesome-copilot provides upgrade pathway analysis. We merge all three."*

### Live Actions:

1. **Show the AppCAT assessment running** against the WebForms solution

2. **When it completes, show the key numbers:**

   | Metric | Value |
   |---|---|
   | Projects analyzed | 1 (WebForms) |
   | Total issues | TBD (run live) |
   | Total incidents | TBD |
   | Total effort (story points) | TBD |
   | Mandatory blockers | TBD |

3. **Walk through the top findings:**
   - **`Runtime.0002`** — legacy .NET Framework targets must be migrated for Linux/container hosts
   - **WebForms-specific:** ASPX pages, code-behind pattern, ViewState, Session — all need complete rearchitecture
   - **`Local.0004`** — file-based log4net appender is a portability and security concern
   - **`Local.0007`** — machine-name dependencies (`Environment.MachineName`) won't work in containers
   - **`Connection.0001`** — connection string patterns need externalization

4. **Open the generated doc:** `versions/agent-upgrades-v1/docs/01-legacy-assessment.md`
   - Show detected frameworks: `.NETFramework v4.7.2` (WebForms app)
   - Show the technology inventory: ASP.NET WebForms, EF 6.2, Autofac.Web (HTTP modules), log4net, AppInsights 2.x, **44 NuGet packages**
   - *"Everything detected automatically — no manual inventory needed."*

5. **Call out the SQL triggers** (Track A tie-in):
   - Open `legacy/eShopLegacyWebFormsSolution/src/eShopLegacyWebForms/Models/Infrastructure/Triggers.sql`
   - *"Three SQL Server triggers. `trg_CatalogItem_AuditLog` logs every catalog change. `trg_Inventory_StockAlert` fires when stock drops below threshold. `trg_CatalogItem_PriceHistory` tracks price changes. All business logic is IN the database — invisible to the application code."*

6. **Call out WebForms complexity:**
   - Open `Catalog/Default.aspx` — *"Server-side data-binding, ListView controls, ObjectDataSource. No API surface at all."*
   - Open `Global.asax.cs` — *"Autofac.Web integration through HTTP modules — WebForms-specific DI that has no equivalent in modern .NET."*

### Key Demo Moment:
> *"WebForms with database triggers — the app doesn't even KNOW half its business logic exists. The triggers fire silently. We need to make all of this visible, testable, and deployable."*

---

## Phase 2: Security Baseline (8 min)

### Narration:

> *"Before we invest in upgrading, we need the security baseline. This gives us a measurable 'before' number."*

### Live Actions:

1. **Show the NuGet CVE check results** (from `appmod-dotnet-cve-check`):
   - 44 packages scanned (WebForms has more dependencies than MVC)
   - **High-risk: `Newtonsoft.Json 12.0.1`** — HIGH severity
   - Advisory: `GHSA-5crp-9r3c-p9vr` (DoS via nested JSON)
   - Autofac.Web 4.0.0 — WebForms-specific DI, no upgrade path (entire DI must change)
   - AppInsights 2.9.1 — deprecated, must migrate to OpenTelemetry

2. **Show the config security findings:**
   - Open `Web.config` — *"Connection string right here in plaintext: `Data Source=(localdb)\MSSQLLocalDB`. Plus Autofac HTTP modules and AppInsights HTTP modules — all registered in web.config."*
   - *"44 packages. Some of these haven't been updated since 2019."*

3. **Show the SQL trigger security concern** (Track A tie-in):
   - Open `Triggers.sql` — *"These triggers execute with elevated database permissions. The audit trigger has access to the ENTIRE row. If someone compromises the DB connection, the triggers amplify the attack surface."*

4. **Show log4net concern:**
   - *"File appender. AppCAT flagged this as mandatory to fix for any cloud target."*

5. **Open the generated doc:** `versions/agent-upgrades-v1/docs/02-security-baseline.md`

6. **Summarize the baseline risk:**
   - Dependency risk: **Elevated** (known high CVE in JSON stack, deprecated packages)
   - Configuration risk: **High** (connection strings, trigger permissions, HTTP modules in plaintext config)
   - Operational risk: **Moderate** (file logging, machine-name assumptions, no structured observability)
   - Authorization risk: **None exists** — no RBAC, no policy enforcement (we'll add OPA in Track B)

### Key Demo Moment:
> *"44 packages, deprecated Application Insights, a high-severity JSON CVE, database triggers with elevated permissions, and zero authorization framework. This is the security case for modernization."*

---

## Phase 3: Modernization Plan (7 min)

### Narration:

> *"Phase 3 is where awesome-copilot and the dotnet-upgrade tool earn their keep. We merge proven migration patterns from both into one plan — not guesswork."*

### Live Actions:

1. **Open the generated plan:** `versions/agent-upgrades-v1/docs/03-modernization-plan.md`

2. **Walk through each step:**

   | Step | What Changes | Security Tie-In |
   |---|---|---|
   | 1. Project system | Legacy csproj → SDK-style, target `net10.0` | Removes obsolete build dependencies |
   | 2. Package migration | EF6→EF Core, Autofac→built-in DI, log4net→Serilog, Newtonsoft→System.Text.Json | Eliminates high-severity CVE |
   | 3. Startup/config | Global.asax→Program.cs, Web.config→appsettings.json+secrets | Eliminates plaintext connection strings |
   | 4. Data/business logic | SP→EF Core LINQ, ADO.NET→async EF, business rules→C# domain | Removes raw SQL injection risk |
   | 5. Validation | Build, test, security re-scan | Quality gates |

3. **Call out the merge:**
   > *"See 'Planning Inputs Merged' at the top — awesome-copilot patterns for package and startup recipes PLUS dotnet-upgrade recommendations for sequencing. Both fed into this plan. That's what the skill enforces."*

4. **Show the risk section:**
   - *"The plan identifies NuGet offline source as a risk and provides the mitigation. This is honest planning, not hope."*

### Key Demo Moment:
> *"Every step resolves a security finding. We don't fix security later — we fix it AS we upgrade."*

---

## Phase 4: Live Code Modernization — Track B: .NET 10 Microservices (25 min)

### Narration:

> *"Now let's see Track B — the core .NET modernization. WebForms becomes a microservice architecture. This is the biggest transformation."*

### Live Actions — 5 Key Transformations:

#### 4A: WebForms → Microservice Project Structure (5 min)

1. **Show legacy:** Open `legacy/eShopLegacyWebFormsSolution/src/eShopLegacyWebForms/`
   - *"WebForms: ASPX pages, code-behind files, Global.asax with Autofac HTTP modules, 44 NuGet packages."*
   - Open `packages.config` — *"44 packages. Autofac.Web, Microsoft.ApplicationInsights.Web, log4net — all Framework-specific."*

2. **Show the microservice template:** Open `templates/dotnet-microservice-template/src/ServiceName/ServiceName.csproj`
   - *"SDK-style. net10.0. 8 clean package groups: Data Access, Observability, Auth, Messaging, Health, gRPC."*

3. **Show the Aspire orchestrator:** Open `templates/aspire-orchestrator-template/src/eShop.AppHost/Program.cs`
   - *"One file orchestrates: PostgreSQL, Redis, Service Bus, Event Hubs, Application Insights, 4 microservices, 2 BFFs, and an OPA sidecar."*

4. **Walk through the bounded contexts** (per `microservice-rules.md`):

   | Legacy (Monolith) | Microservice | Owns |
   |---|---|---|
   | CatalogService + CatalogDBContext | **Catalog Service** | Products, brands, types |
   | (Triggers: StockAlert) | **Inventory Service** | Stock levels, reorder |
   | (Static file serving) | **Image Service** | Product images, CDN |
   | (Manual SQL reports) | **Reporting Service** | Analytics, event sourcing |

#### 4B: Startup Migration — Global.asax → Program.cs (5 min)

1. **Show legacy:** Open `Global.asax.cs`
   - *"Autofac ContainerBuilder with RegisterType for every service, RouteConfig, BundleConfig, EF6 initializer, Session MachineName — this is WebForms ceremony."*

2. **Show modern:** Open `templates/dotnet-microservice-template/src/ServiceName/Program.cs`
   - *"Everything in one file. Serilog, Entra ID auth, RBAC + OPA authorization, dual-provider EF Core, MassTransit for messaging, OpenTelemetry for observability."*
   - Point out: HTTPS redirect, security headers middleware, health checks

3. **Key security additions** (ties back to Phase 2 findings):
   - `builder.Services.AddAuthentication().AddMicrosoftIdentityWebApi()` — *"Entra ID. No more anonymous access."*
   - `OpaAuthorizationHandler` — *"Fine-grained policy enforcement via OPA sidecar."*
   - Security headers middleware — *"HSTS, X-Content-Type-Options, X-Frame-Options"*
   - `UseSerilogRequestLogging()` with PII scrubbing

#### 4C: DB Triggers → Domain Events ⭐ Star of Track A+B (7 min)

1. **Show legacy SQL triggers:** Open `Triggers.sql`
   - *"Three triggers that fire silently. The application doesn't even know they exist."*

2. **Walk through each trigger's modernized replacement:**

   | SQL Trigger | .NET 10 Replacement | Pattern |
   |---|---|---|
   | `trg_CatalogItem_AuditLog` | `SaveChangesInterceptor` (EF Core) | Intercepts all entity changes, writes structured audit log |
   | `trg_Inventory_StockAlert` | Domain Event → MediatR → Service Bus | `StockBelowThresholdEvent` published, consumed by Inventory Service |
   | `trg_CatalogItem_PriceHistory` | Domain Event → Event Hub | `PriceChangedEvent` streamed to `price-changes` Event Hub for analytics |

3. **Show the Event Hub integration** (from `microservice-rules.md`):
   ```
   Catalog Service → PriceChangedEvent → Event Hubs (price-changes) → Reporting Service
   Inventory Service → StockAlertEvent → Event Hubs (stock-alerts) → Dashboard
   Audit Interceptor → AuditEvent → Event Hubs (audit-events) → Compliance
   ```

4. **Key insight:**
   > *"Every trigger becomes a domain event. Instead of silent side-effects in the database, we have explicit, observable, testable events flowing through Event Hubs and Service Bus. The Aspire dashboard shows them all in real time."*

#### 4D: Authorization — None → RBAC + OPA (5 min)

1. **Show legacy:** *"The WebForms app has ZERO authorization. Anyone with the URL can access anything."*

2. **Show the three-layer model** (from `opa-rbac-rules.md`):
   - **Layer 1: Azure RBAC** — Managed Identity for service-to-service
   - **Layer 2: ASP.NET Core Policies** — Role-based (Admin, Reader, InventoryManager)
   - **Layer 3: OPA Sidecar** — Fine-grained Rego policies (brand-scoped access)

3. **Show the OPA handler in Program.cs:**
   ```csharp
   builder.Services.AddAuthorizationBuilder()
       .AddPolicy("Admin", policy => policy.RequireRole("Admin"))
       .AddPolicy("OpaAuthorized", policy => policy.AddRequirements(new OpaAuthorizationRequirement()));
   ```

4. **Show Aspire integration:** Open `templates/aspire-orchestrator-template/src/eShop.AppHost/Program.cs`
   - *"OPA runs as a sidecar container in Aspire. Every microservice connects to it."*

#### 4E: New Capabilities — Event-Driven + Aspire Dashboard (3 min)

1. **Show** the Service Bus queue/topic configuration in Aspire:
   - `inventory-commands` queue, `catalog-commands` queue, `domain-events` topic
   - *"Commands go to queues. Events go to topics with multiple subscribers."*

2. **Show** Event Hubs configuration:
   - `price-changes`, `stock-alerts`, `audit-events`
   - *"High-throughput streaming for analytics. These replace what the triggers were silently dumping into side tables."*

3. **Show** the Aspire dashboard concept:
   > *"When you run `dotnet run` in the AppHost, the Aspire dashboard shows all services, their health, traces, logs, and metrics — including the Kotlin BFF and React BFF."*

### Key Demo Moment:
> *"From a monolithic WebForms app with silent database triggers to an observable microservice architecture with explicit domain events, three layers of authorization, and a unified Aspire dashboard."*

---

## Phase 4B: Track A — SQL Server → PostgreSQL + Trigger Migration (12 min)

### Narration:

> *"Track A is the database journey. We have SQL Server with triggers in the WebForms app AND stored procedures in the MVC variant. Both need to migrate to PostgreSQL AND have their logic extracted into .NET 10 code."*

### Live Actions:

#### Step 1: Show the SQL Triggers (3 min)

1. **Open** `legacy/eShopLegacyWebFormsSolution/src/eShopLegacyWebForms/Models/Infrastructure/Triggers.sql`
   - *"Three triggers with supporting tables."*

2. **Walk through each trigger:**

   | Trigger | Fires On | What It Does | Why It's a Problem |
   |---|---|---|---|
   | `trg_CatalogItem_AuditLog` | INSERT, UPDATE, DELETE on Catalog | Writes change + old/new values to AuditLog table | Invisible to app, no structured logging, elevated DB permissions |
   | `trg_Inventory_StockAlert` | UPDATE on Catalog (stock drop) | Inserts row into StockAlerts when stock < threshold | Silent side-effect, no notification beyond DB, untestable |
   | `trg_CatalogItem_PriceHistory` | UPDATE on Catalog (price change) | Records old/new price in PriceHistory | Hidden business rule, no analytics pipeline, no streaming |

3. **Key point:** *"The application code has NO idea these triggers exist. They fire silently on every write. In production, this means invisible performance impact, invisible security implications, and impossible-to-test business logic."*

#### Step 2: Show the Stored Procedures (reference MVC variant) (2 min)

1. **Open** `legacy/eShopLegacyMVCSolution/src/eShopLegacyMVC/Models/Infrastructure/StoredProcedures.sql`
   - *"7 T-SQL stored procedures in the MVC variant. The customer likely has BOTH patterns — triggers AND stored procs."*

#### Step 3: Show the PostgreSQL Translation Path (3 min)

1. **Open** `legacy/eShopLegacyMVCSolution/src/eShopLegacyMVC/Models/Infrastructure/StoredFunctions_PostgreSQL.sql`
   - *"PL/pgSQL translations of the stored procedures — intermediate validation step."*

2. **Walk through key T-SQL → PL/pgSQL differences:**

   | T-SQL | PL/pgSQL | Example |
   |---|---|---|
   | `DECLARE @var TYPE` | `DECLARE var TYPE` | No @ prefix |
   | `BEGIN TRY...CATCH` | `BEGIN...EXCEPTION` | Different error blocks |
   | `GETDATE()` | `NOW()` | Different date funcs |
   | `IDENTITY(1,1)` | `GENERATED ALWAYS AS IDENTITY` | Different auto-increment |
   | Triggers (AFTER INSERT/UPDATE) | Trigger Functions + CREATE TRIGGER | Functions are separate |

#### Step 4: Show the Final State — C# Domain Events (4 min)

1. **Walk through the trigger → .NET 10 mapping:**

   | SQL Trigger | .NET 10 Replacement | Messaging |
   |---|---|---|
   | `trg_CatalogItem_AuditLog` | `EF Core SaveChangesInterceptor` | Structured log → Event Hub (`audit-events`) |
   | `trg_Inventory_StockAlert` | `StockBelowThresholdEvent` + MediatR handler | Service Bus queue (`inventory-commands`) |
   | `trg_CatalogItem_PriceHistory` | `PriceChangedEvent` + domain event | Event Hub (`price-changes`) → Reporting |

2. **Show dual DB provider:** Open `templates/dotnet-microservice-template/src/ServiceName/Program.cs`
   - *"One config switch: `DatabaseProvider = PostgreSQL` or `SqlServer`. The app runs on both."*

3. **Open** `templates/dotnet-microservice-template/src/ServiceName/appsettings.json`
   - *"Switchable connection strings. PostgreSQL Flexible Server with Entra ID passwordless auth option."*

### Key Demo Moment:
> *"Three transformations happening simultaneously: SQL Server → PostgreSQL (database migration), triggers → domain events (architecture), silent side-effects → observable streaming (operations). The PL/pgSQL step validates we understood the SQL correctly. The C# domain events make it testable and observable."*

---

## Phase 4C: Track C — Kotlin BFF (15 min)

### Narration:

> *"Track C is a greenfield capability — a Kotlin BFF for mobile and partner APIs. The legacy app had no API surface at all. WebForms served HTML directly. We're creating what didn't exist before."*

### Live Actions:

#### Step 1: Show the Kotlin BFF Template (5 min)

1. **Open** `templates/kotlin-bff-template/` — show the project structure:
   - *"Ktor 3.x server, Kotlin 2.0, JDK 21. Clean separation: plugins, routes, clients, models."*

2. **Open** `build.gradle.kts`
   - *"Ktor server + client, Resilience4j circuit breakers, MSAL4J for Azure Entra ID, OpenTelemetry, Logstash JSON logging."*

3. **Open** `src/main/kotlin/com/eshop/bff/Application.kt`
   - *"Module-based: configureSerialization, configureSecurity, configureMonitoring, routes. Clean Kotlin idiom."*

#### Step 2: BFF Aggregation Pattern (5 min)

1. **Open** `src/main/kotlin/com/eshop/bff/routes/CatalogRoutes.kt`
   - *"This is the BFF pattern in action. One route aggregates data from TWO microservices — Catalog + Inventory — using Kotlin coroutines for parallel downstream calls."*
   - Point out the `coroutineScope { async { ... } }` pattern
   - *"The frontend gets a single enriched response with product details AND stock availability. No multiple API calls from the client."*

2. **Open** `src/main/kotlin/com/eshop/bff/clients/CatalogServiceClient.kt`
   - *"Circuit breaker per downstream service. 50% failure threshold, 30-second wait in open state. If the Catalog Service is down, the BFF degrades gracefully instead of cascading failures."*

3. **Show the BFF rules:** Open `.github/rules/bff-rules.md`
   - *"Core rule: ONE BFF per frontend. The Kotlin BFF serves mobile/partner APIs. The React BFF serves the web frontend. They NEVER share aggregation logic."*

#### Step 3: Authentication & Observability (3 min)

1. **Open** `src/main/kotlin/com/eshop/bff/plugins/Security.kt`
   - *"JWT validation against Azure Entra ID. Same identity provider as the .NET services."*

2. **Open** `src/main/kotlin/com/eshop/bff/plugins/Monitoring.kt`
   - *"Micrometer metrics exported via OTLP to the same OpenTelemetry collector. JVM metrics, call logging with correlation IDs."*

3. **Show** `Dockerfile`
   - *"Multi-stage build: Gradle build stage → JRE-only Alpine runtime. Non-root user. Same security posture as the .NET services."*

#### Step 4: Aspire Integration (2 min)

1. **Open** `templates/aspire-orchestrator-template/src/eShop.AppHost/Program.cs`
   - Point to the Kotlin BFF section:
     ```csharp
     var kotlinBff = builder.AddDockerfile("kotlin-bff", "../../templates/kotlin-bff-template")
         .WithReference(redis)
         .WithEnvironment("CATALOG_SERVICE_URL", catalogService.GetEndpoint("http"))
         .WithEnvironment("INVENTORY_SERVICE_URL", inventoryService.GetEndpoint("http"));
     ```
   - *"Aspire orchestrates the Kotlin BFF as a Docker container. Service discovery URLs injected automatically."*

### Key Demo Moment:
> *"From zero API surface to a production-ready Kotlin BFF with circuit breakers, coroutine-based async, JWT auth, and full observability — all orchestrated by Aspire alongside the .NET services."*

---

## Phase 4D: Track D — React BFF (12 min)

### Narration:

> *"Track D is the web frontend. React 19 Server Components act as the BFF layer — the server-side data fetching IS the BFF. No separate API gateway needed."*

### Live Actions:

#### Step 1: Show the React BFF Template (4 min)

1. **Open** `templates/react-bff-template/` — show the structure:
   - *"Next.js 15 App Router, TypeScript strict mode, Tailwind CSS, MSAL.js for auth."*

2. **Open** `package.json`
   - *"React 19, Next.js 15, @azure/msal-react, Vitest for testing. Clean dependency set."*

3. **Open** `next.config.mjs`
   - *"CSP headers, security headers, Permissions-Policy — all baked into the config. Every response has X-Content-Type-Options: nosniff, X-Frame-Options: DENY, and a real Content-Security-Policy."*

#### Step 2: Server Components as BFF (5 min)

1. **Open** `src/app/catalog/page.tsx`
   - *"This is a React Server Component. It fetches data server-side on every request — or with ISR every 30 seconds. The browser NEVER calls the backend directly. The server component IS the BFF."*
   - Point out: `async function getCatalogItems()` fetches from `CATALOG_SERVICE_URL`
   - *"No loading spinners. No client-side waterfall. Data is already in the HTML when it reaches the browser."*

2. **Open** `src/app/api/catalog/route.ts`
   - *"For client components that need dynamic data, we have API Route Handlers. This one aggregates Catalog + Inventory with parallel fetches and graceful fallbacks."*
   - Point out: `AbortSignal.timeout(3000)` for circuit-breaker-like behavior
   - *"If the Inventory Service is slow, the catalog still loads — just without stock data."*

#### Step 3: Authentication (2 min)

1. **Open** `src/lib/auth-config.ts`
   - *"MSAL.js configured for Azure Entra ID. Session storage, not local storage — that's a security requirement."*

2. **Open** `src/app/providers/msal-provider.tsx`
   - *"Client component that wraps the app. The MSAL context is available everywhere but tokens are NEVER exposed to the browser."*

#### Step 4: Aspire Integration (1 min)

1. **Open** `templates/aspire-orchestrator-template/src/eShop.AppHost/Program.cs`
   - Point to the React BFF section:
     ```csharp
     var reactBff = builder.AddNpmApp("react-bff", "../../templates/react-bff-template", "dev")
         .WithEnvironment("CATALOG_SERVICE_URL", catalogService.GetEndpoint("http"))
         .WithEnvironment("INVENTORY_SERVICE_URL", inventoryService.GetEndpoint("http"));
     ```
   - *"Aspire runs the Next.js app as an npm process. Same dashboard, same service discovery."*

### Key Demo Moment:
> *"React Server Components are the BFF. No separate BFF server. No API gateway. The server-side rendering IS the aggregation layer. And it's all visible in the Aspire dashboard alongside the .NET services and the Kotlin BFF."*

---

## Phase 5: Security Re-Scan — After (5 min)

### Narration:

> *"Remember the baseline: connection strings in plaintext, a high-severity JSON CVE, file-based logging concerns. Let's see where we are now."*

### Live Actions:

1. **Show the modernized CVE check results:**
   - Packages scanned across all .NET services
   - **0 vulnerabilities found**
   - *"Zero. Every package in the modern stack is clean."*

2. **Show the cross-track security posture:**

   | Metric | Before (WebForms) | After (Microservices + BFFs) | Delta |
   |---|---|---|---|
   | Packages with CVEs | HIGH (Newtonsoft.Json) | 0 | **100% resolved** |
   | Connection string exposure | Plaintext in Web.config | User Secrets / env vars | **Eliminated** |
   | File-based logging | log4net file appender | Serilog structured → Azure Monitor | **Eliminated** |
   | Authorization | None | 3-layer RBAC + OPA | **New capability** |
   | Database triggers | Elevated DB permissions | Domain events in C# | **Attack surface reduced** |
   | CSP headers | None | Full CSP on React BFF | **New capability** |
   | Token storage | N/A | sessionStorage (not localStorage) | **Secure by default** |
   | Circuit breakers | None | Resilience4j (Kotlin) + timeout (React) | **Resilience added** |

3. **Open the comparison doc:** `versions/agent-upgrades-v1/docs/05-security-comparison.md`

### Key Demo Moment:
> *"Zero known CVEs in the modernized package set. That's the security story."*

---

## Phase 6: Build & Test Validation (5 min)

### Narration:

> *"Trust but verify. Every stored procedure business rule now has a unit test."*

### Live Actions:

1. **Show the test project:** `versions/agent-upgrades-v1/modernized/tests/eShopModernized.Tests/`

2. **Open** `CatalogItemInventoryTests.cs` — walk through test names:
   - `AdjustStock_SaleExceedsStock_ThrowsInvalidOperation` — *"Rule 1 from sp_UpdateInventory"*
   - `AdjustStock_StockDropsBelowThreshold_SetsOnReorderTrue` — *"Rule 3"*

3. **Run build and test** (requires `nuget.org` source configured):
   ```powershell
   cd versions\agent-upgrades-v1\modernized
   dotnet test eShopModernized.sln -c Release
   ```

4. **Show results:** 29 tests, all passing *(or show validation-summary.md if NuGet source is offline)*

5. **If NuGet offline source blocks restore:**
   - Open `versions/agent-upgrades-v1/logs/validation-summary.md`
   - *"The validation log honestly records what happened — NU1101 restore errors because this machine only has the VS Offline Packages source. Add nuget.org and it builds clean. The log is the audit trail."*
   - Quick fix:
     ```powershell
     dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org
     dotnet test eShopModernized.sln -c Release
     ```

### Key Demo Moment:
> *"In the legacy app, you could NOT test sp_UpdateInventory without a database. Now you can test all 4 business rules with zero infrastructure."*

---

## Phase 7: Architecture Documentation (7 min)

### Narration:

> *"Phase 7 generates before-and-after architecture diagrams — automatically. Now they show the full microservice + BFF architecture."*

### Live Actions:

1. **Open** `versions/agent-upgrades-v1/docs/07-architecture-documentation.md` in VS Code preview

2. **Walk through key diagrams:**
   - **Before:** WebForms monolith with SQL triggers (warning nodes) → single DB with hidden side-effects
   - **After:** Microservice architecture with 4 services + 2 BFFs + OPA + Aspire
   - **Event flow diagram:** Domain events flowing through Service Bus (commands) and Event Hubs (streaming)
   - **BFF topology:** Kotlin BFF (mobile/partner) + React BFF (web) → shared microservice layer
   - **Authorization layers:** Azure RBAC → ASP.NET policies → OPA Rego policies
   - **Database diagram:** Monolith SQL Server → database-per-service PostgreSQL

3. **Show the Aspire orchestrator diagram** from the template README:
   - *"The ASCII diagram in the Aspire template shows every service, database, cache, message broker, and their connections."*

4. **Key talking point:**
   > *"These are Mermaid diagrams — they live in markdown, they render in VS Code, GitHub, Azure DevOps. No Visio licenses needed. And they document FOUR technology stacks: .NET, Kotlin, React, and Aspire."*

---

## Phase 8: Deployment Planning (8 min)

### Narration:

> *"The question every customer asks: how do we get ALL of this to production — 4 microservices, 2 BFFs, OPA, Event Hubs, PostgreSQL?"*

### Live Actions:

1. **Open** `versions/agent-upgrades-v1/docs/08-deployment-plan.md`

2. **Walk through the deployment options:**

   | Option | Components | Best For | Monthly Cost |
   |---|---|---|---|
   | A: Azure Container Apps | All services + BFFs + OPA | **Recommended start** — scale-to-zero, managed Dapr | ~$600/mo |
   | B: AKS | Full Kubernetes with Aspire manifest | Enterprise scale, multi-region | ~$900/mo |
   | C: Hybrid | App Service (.NET) + Container Apps (Kotlin/React BFFs) | Gradual migration | ~$750/mo |

3. **Show the per-service deployment:**

   | Service | Container | Port | Database |
   |---|---|---|---|
   | Catalog Service | .NET 10 Alpine | 5001 | PostgreSQL (catalogdb) |
   | Inventory Service | .NET 10 Alpine | 5002 | PostgreSQL (inventorydb) |
   | Kotlin BFF | JRE 21 Alpine | 8080 | Redis (cache) |
   | React BFF | Node 22 Alpine | 3000 | Redis (cache) |
   | OPA | OPA official | 8181 | ConfigMap (policies) |

4. **Show the Aspire deployment workflow:**
   > *"Aspire generates deployment manifests. For Container Apps, `azd up` deploys everything. For AKS, Aspire generates Kubernetes YAML. The Aspire dashboard is your local dev experience; Azure Portal is the production experience."*

5. **Recommendation:**
   > *"Start with Container Apps. Scale-to-zero for the BFFs saves money. When you need multi-region or advanced networking, move to AKS. The containerized services don't change — only the orchestration does."*

---

## Boilerplate Templates Deep Dive (5 min)

### Narration:

> *"Let me show you the accelerator that makes this REPEATABLE. Every technology track has a boilerplate template your team can scaffold from."*

### Live Actions:

1. **Show all 4 templates in the explorer:**

   | Template | Stack | Key Files |
   |---|---|---|
   | `templates/dotnet-microservice-template/` | .NET 10, EF Core, MassTransit, OPA | Program.cs, Dockerfile |
   | `templates/kotlin-bff-template/` | Ktor 3.x, Resilience4j, MSAL4J | Application.kt, CatalogRoutes.kt |
   | `templates/react-bff-template/` | Next.js 15, React 19, MSAL.js | catalog/page.tsx, api/catalog/route.ts |
   | `templates/aspire-orchestrator-template/` | .NET Aspire 9.1, PostgreSQL, Redis, Event Hubs | Program.cs (full orchestrator) |

2. **Show the rules files:**
   - `.github/rules/bff-rules.md` — *"Cross-cutting BFF pattern rules. ONE BFF per frontend."*
   - `.github/rules/kotlin-bff-rules.md` — *"Kotlin coding standards: Ktor preferred, coroutine-based, Resilience4j."*
   - `.github/rules/react-bff-rules.md` — *"React rules: Next.js App Router, Server Components, no dangerouslySetInnerHTML."*
   - `.github/rules/microservice-rules.md` — *"Microservice architecture: DDD bounded contexts, event-driven, MassTransit."*
   - `.github/rules/opa-rbac-rules.md` — *"Three-layer auth: Azure RBAC → ASP.NET policies → OPA Rego."*

3. **Key point:**
   > *"These rules + templates mean a new team member can scaffold a new microservice or BFF in 15 minutes. The patterns are enforced, the security is baked in, and Aspire wires it all together."*

---

## Reusable Customer Handoff (3 min)

### Narration:

> *"Everything I just showed you is packaged as reusable assets your team can run on OTHER applications — not just this one."*

### Live Actions:

1. **Show the skill:** `.github/skills/dotnet10-modernization-customer/SKILL.md`
   - *"Single source of truth. 8 phases, quality gates, output contract — all documented."*

2. **Show the agent:** `.github/agents/appmodernization-dotnet.agent.md`
   - *"Reads the skill and has access to every tool we used today."*

3. **Show the output contract:**

   | Output | Path | Phase |
   |---|---|---|
   | Legacy assessment | `versions/[run]/docs/01-legacy-assessment.md` | 1 |
   | Security baseline | `versions/[run]/docs/02-security-baseline.md` | 2 |
   | Modernization plan | `versions/[run]/docs/03-modernization-plan.md` | 3 |
   | Modernized code | `versions/[run]/modernized/` | 4 |
   | DB migration evidence | `versions/[run]/docs/04b-database-migration.md` | 4B |
   | Security comparison | `versions/[run]/docs/05-security-comparison.md` | 5 |
   | Validation log | `versions/[run]/logs/validation-summary.md` | 6 |
   | Architecture docs | `versions/[run]/docs/07-architecture-documentation.md` | 7 |
   | Deployment plan | `versions/[run]/docs/08-deployment-plan.md` | 8 |

4. **Show the boilerplate templates:**
   > *"The templates are the EXTRA value. Point your team at `templates/`, follow the rules files, and scaffold new services using the same patterns demonstrated today."*

5. **Key point:**
   > *"The orchestration is in .github. The results are in versions/. The templates are in templates/. Clean separation. You can version your runs, compare them, audit every decision, and scaffold new services with the same quality bar."*

---

## Closing — Recap (5 min)

### Narration:

> *"Let me recap what we just did across all four tracks:"*

> 1. *"We detected a legacy .NET Framework 4.7.2 WebForms app with SQL Server triggers, 44 NuGet packages, and zero authorization — assessed by AppCAT with effort identified automatically."*

> 2. *"We ran a security baseline — found a high-severity CVE in Newtonsoft.Json, connection strings in plaintext, database triggers with elevated permissions, and no auth framework at all."*

> 3. *"We created a modernization plan that merges awesome-copilot patterns AND dotnet-upgrade recommendations — security fixes baked into every step."*

> 4. *"**Track B:** We decomposed the monolith into 4 microservices with DDD bounded contexts, Event Hubs for streaming, Service Bus for commands, and three-layer RBAC + OPA authorization."*

> 5. *"**Track A:** We migrated SQL Server triggers to domain events — audit logging became an EF Core interceptor, stock alerts became MediatR events on Service Bus, price tracking became Event Hub streaming. Plus stored procedures translated to PL/pgSQL and then to C# domain code."*

> 6. *"**Track C:** We created a Kotlin BFF from scratch — Ktor 3.x with circuit breakers, coroutine-based async, MSAL4J auth, full observability."*

> 7. *"**Track D:** We created a React BFF with Next.js 15 — React Server Components as the BFF layer, CSP headers, MSAL.js auth, ISR for catalog pages."*

> 8. *"We wired EVERYTHING together with .NET Aspire — PostgreSQL, Redis, Service Bus, Event Hubs, 4 microservices, 2 BFFs, and an OPA sidecar — all in one orchestrator file."*

> 9. *"We re-scanned — zero known CVEs, three layers of authorization, and security headers on every response."*

> 10. *"We generated architecture diagrams, a deployment roadmap for Container Apps and AKS, and packaged it ALL as reusable assets: skill, agent, rules files, and boilerplate templates."*

> *"Four tracks, one workspace, one demo lead. From WebForms with silent triggers to an observable, authorized, event-driven microservice architecture with polyglot BFFs."*

---

## Backup / Recovery Plan

| Issue | Recovery |
|---|---|
| Copilot agent slow or unresponsive | Switch to pre-generated docs in `docs/` folder |
| AppCAT install fails | Show the JSON report already at `legacy/eShopLegacyWebFormsSolution/.github/appmod/dotnet-appcat/result/report.json` |
| sec-check scan hangs | Show `versions/agent-upgrades-v1/docs/02-security-baseline.md` |
| `dotnet build` fails (offline NuGet) | Show `versions/agent-upgrades-v1/logs/validation-summary.md` — explain the offline source blocker and add `nuget.org` live |
| `dotnet test` fails | Show test source files and the SP-to-test mapping |
| Mermaid diagrams don't render | Paste into [mermaid.live](https://mermaid.live) or show screenshots |
| HVE Core extension not installed | Use standard Copilot Chat with manual prompts |
| Prompt file not recognized | Select `appmodernization-dotnet` agent directly and paste skill instructions |
| Kotlin BFF won't build | Show template source files and the `build.gradle.kts` — explain JDK 21 requirement |
| React BFF won't start | Show template source files — explain Node.js 22 requirement, `npm install` first |
| Aspire dashboard not opening | Show the `Program.cs` and explain the architecture from the ASCII diagram |

### Quick NuGet Fix (if needed live):
```powershell
dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org
cd versions\agent-upgrades-v1\modernized
dotnet test eShopModernized.sln -c Release
```

### Reset for a Fresh Run:
```powershell
.\versions\agent-upgrades-v1\run-replay.ps1
```

---

## Workspace Structure

```
sbux-appmod-demo/  (or kfolkes/krystal-iaa-demo)
├── legacy/                              ← Existing eShopModernizing repo
│   ├── eShopLegacyWebFormsSolution/     ← PRIMARY: WebForms (.NET 4.7.2)
│   │   └── src/eShopLegacyWebForms/
│   │       ├── Global.asax.cs                  ← Legacy entry point (Autofac HTTP modules)
│   │       ├── Web.config                      ← Connection strings in plaintext, HTTP modules
│   │       ├── packages.config                 ← 44 NuGet packages
│   │       ├── Catalog/                        ← ASPX pages (Default, Create, Edit, Delete, Details)
│   │       ├── Models/Infrastructure/
│   │       │   ├── Triggers.sql                ← 3 SQL triggers + 3 tables (Track A demo)
│   │       │   └── CatalogDBInitializer*.sql   ← HiLo sequence scripts
│   │       └── Services/
│   │           └── CatalogService.cs           ← EF6 LINQ service
│   └── eShopLegacyMVCSolution/          ← SECONDARY: MVC variant (for SP demos)
│       └── src/eShopLegacyMVC/
│           └── Models/Infrastructure/
│               ├── StoredProcedures.sql         ← 7 T-SQL stored procedures
│               └── StoredFunctions_PostgreSQL.sql ← PL/pgSQL translations
│
├── templates/                           ← NEW: Boilerplate templates (all 4 tracks)
│   ├── dotnet-microservice-template/    ← Track B: .NET 10 microservice
│   │   ├── src/ServiceName/
│   │   │   ├── ServiceName.csproj              ← SDK-style, net10.0, dual DB
│   │   │   ├── Program.cs                      ← Serilog, Entra ID, OPA, MassTransit, OTEL
│   │   │   └── appsettings.json
│   │   ├── Dockerfile                          ← Multi-stage, Alpine, non-root
│   │   └── README.md
│   ├── kotlin-bff-template/             ← Track C: Kotlin BFF (Ktor 3.x)
│   │   ├── build.gradle.kts                    ← Ktor, Resilience4j, MSAL4J, OTEL
│   │   ├── src/main/kotlin/com/eshop/bff/
│   │   │   ├── Application.kt                  ← Module entry point
│   │   │   ├── plugins/                        ← Serialization, Security, Monitoring, HTTP, StatusPages
│   │   │   ├── routes/                         ← CatalogRoutes (BFF aggregation), Inventory, Health
│   │   │   ├── clients/                        ← CatalogServiceClient, InventoryServiceClient (circuit breaker)
│   │   │   └── models/
│   │   ├── Dockerfile                          ← Multi-stage, JRE Alpine, non-root
│   │   └── README.md
│   ├── react-bff-template/              ← Track D: React BFF (Next.js 15)
│   │   ├── src/app/
│   │   │   ├── layout.tsx                      ← Root layout with MSAL provider
│   │   │   ├── catalog/page.tsx                ← Server Component BFF data fetching
│   │   │   ├── api/catalog/route.ts            ← API Route aggregation endpoint
│   │   │   └── providers/msal-provider.tsx     ← Auth wrapper
│   │   ├── src/lib/auth-config.ts              ← MSAL configuration
│   │   ├── next.config.mjs                     ← CSP + security headers
│   │   ├── Dockerfile                          ← Multi-stage, Node Alpine, non-root
│   │   └── README.md
│   └── aspire-orchestrator-template/    ← Aspire AppHost
│       ├── src/eShop.AppHost/
│       │   ├── eShop.AppHost.csproj            ← Aspire 9.1, PostgreSQL, Redis, Service Bus, Event Hubs
│       │   └── Program.cs                      ← Full orchestrator (all services + BFFs + OPA)
│       └── README.md                           ← ASCII architecture diagram
│
├── .github/                             ← All orchestration (agents, skills, prompts, rules)
│   ├── agents/
│   │   ├── appmodernization-dotnet.agent.md
│   │   └── pm-migration-agent.md
│   ├── skills/
│   │   ├── dotnet-modernization/SKILL.md
│   │   └── dotnet10-modernization-customer/SKILL.md
│   ├── prompts/
│   │   └── dotnet10.modernize.agent-upgrades-v1.prompt.md
│   └── rules/                           ← NEW: Architecture rules
│       ├── bff-rules.md                        ← Cross-cutting BFF pattern rules
│       ├── kotlin-bff-rules.md                 ← Kotlin/Ktor coding standards
│       ├── react-bff-rules.md                  ← React/Next.js rules
│       ├── microservice-rules.md               ← DDD, event-driven, MassTransit
│       └── opa-rbac-rules.md                   ← 3-layer authorization (RBAC + OPA)
│
├── versions/
│   └── agent-upgrades-v1/               ← This run's isolated outputs
│       ├── docs/                                ← Phase evidence documents
│       ├── modernized/                          ← .NET 10 application
│       ├── logs/                                ← Build/test evidence
│       └── run-replay.ps1                       ← Reset script
│
├── modernized/                          ← Shared modernized app
├── docs/                                ← Pre-generated backup (safety net)
├── hve-core/                            ← Microsoft HVE Core RPI framework
├── sec-check/                           ← Security scanning toolkit
└── DEMO-SCRIPT.md                       ← This file
```

---

## Demo Timeline Summary (~150 min / 2.5 hours)

| Time | Phase / Track | What Happens | Key Number |
|---|---|---|---|
| 0:00 | Opening | Set the scene — show workspace, templates, rules, triggers | 4 tracks, 5 rules, 4 templates |
| 0:05 | Phase 0 | One-click bootstrap, AppCAT install | 1 prompt → 8 phases |
| 0:10 | Phase 1 | Legacy assessment — WebForms, 44 packages, triggers, ASPX | 10+ issues, ~80 story points |
| 0:20 | Phase 2 | Security baseline — CVEs, trigger audit, auth gaps | 1 HIGH CVE (Newtonsoft.Json 12.0.1) |
| 0:28 | Phase 3 | Modernization plan — awesome-copilot + upgrade merged | Monolith → 4 microservices + 2 BFFs |
| 0:35 | **Track B** (Phase 4) | .NET 10 microservices — decomposition, DI, RBAC+OPA, events | 573 → 30 lines (csproj) |
| 1:00 | **Track A** (Phase 4B) | SQL Server → PostgreSQL — triggers → domain events | 3 triggers → DomainEventPublisher |
| 1:12 | **Track C** (Phase 4C) | Kotlin BFF — Ktor 3.x, Resilience4j, gRPC, MSAL4J | Template → running BFF in ~15 min |
| 1:27 | **Track D** (Phase 4D) | React BFF — Next.js 15 Server Components, MSAL.js | Template → running UI in ~12 min |
| 1:39 | Phase 5 | Cross-track security re-scan — 8 metrics across all services | 0 HIGH CVEs in modern stack |
| 1:47 | Phase 6 | Build & test — all services + BFFs | 29+ tests, green builds |
| 1:52 | Phase 7 | Architecture docs — microservice diagrams, BFF flow, Aspire | Mermaid + Aspire topology |
| 1:57 | Phase 8 | Deployment plan — Container Apps + AKS, per-service table | 6 services + OPA sidecar |
| 2:05 | Templates | Boilerplate templates deep dive — all 4 templates | Reusable accelerators |
| 2:10 | Handoff | Reusable assets — skill + agent + prompt + templates + rules | Full customer package |
| 2:15 | Close | 10-point recap across all 4 tracks | — |
