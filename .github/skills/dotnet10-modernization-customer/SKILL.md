---
name: dotnet10-modernization-customer
description: Customer-ready reusable accelerator to run phases 1-8 of .NET modernization from unknown source versions to .NET 10 by combining HVE Core agents, AppMod-Dotnet tools, sec-check, awesome-copilot patterns, and the dotnet-upgrade tool. Includes microservice decomposition, Kotlin BFF, React BFF, and .NET Aspire orchestration.
version: 3.0.0
author: Starbucks AppMod Demo Team
maturity: stable
requires:
  agents:
    - task-researcher
    - task-planner
    - rpi-agent
    - appmodernization-dotnet
    - sechek.security-scanner
    - pm-migration-agent
  tools:
    - appmod-dotnet-install-appcat
    - appmod-dotnet-run-assessment
    - appmod-dotnet-build-project
    - appmod-dotnet-cve-check
    - appmod-dotnet-run-test
    - mssql_connect
    - mssql_list_tables
    - mssql_run_query
    - pgsql_migration_show_report
trigger_phrases:
  - "upgrade unknown .net app to .net 10"
  - "run app modernization phases 1-8"
  - "customer modernization accelerator"
  - "framework version unknown upgrade"
  - "modernize .net application"
  - "net framework to .net 10"
  - "modernize with microservices and bff"
  - "kotlin bff scaffold"
  - "react bff scaffold"
  - "aspire orchestration"
---

# Customer Reusable Skill — .NET to .NET 10

This is the **single source of truth** for running phases 1-8 of .NET modernization.
All orchestration lives here. `docs/` only holds generated results.

---

## When to Use

- Customer has a legacy .NET application and source framework version may be unknown.
- Customer wants a repeatable process with audit-ready artifacts.
- Customer requires security proof before and after modernization.
- Customer needs microservice decomposition with BFF layer (Kotlin and/or React).
- Customer wants .NET Aspire orchestration for local development and cloud deployment.

## 4-Track Architecture

This skill produces a modernized architecture across 4 tracks:

| Track | Scope | Template | Key Technologies |
|---|---|---|---|
| **A** | SQL Server → PostgreSQL + Trigger → Domain Events | — | EF Core dual-provider, pgLoader, DomainEventPublisher |
| **B** | WebForms → .NET 10 microservices | `templates/dotnet-microservice-template/` | MassTransit, Event Hubs, Service Bus, RBAC+OPA, OTEL |
| **C** | Kotlin BFF (Ktor 3.x) | `templates/kotlin-bff-template/` | Ktor, Resilience4j, MSAL4J, gRPC, coroutines |
| **D** | React BFF (Next.js 15) | `templates/react-bff-template/` | Server Components, MSAL.js, Tailwind, API Routes |

Cross-cutting orchestration uses `templates/aspire-orchestrator-template/` and architecture rules in `.github/rules/`.

## Inputs

| Input | Required | Default |
|---|---|---|
| `legacyPath` | Yes | — |
| `targetFramework` | No | `net10.0` |
| `dbScriptsPath` | No | auto-detected |
| `deploymentConstraints` | No | none |

---

## Toolchain — Why Three Sources

| Source | Role | Strength |
|---|---|---|
| **HVE Core agents** | Structured RPI orchestration | Deep qualitative analysis and planning |
| **AppMod-Dotnet tools** | Deterministic assessment + build validation | Objective compatibility telemetry, CVE data |
| **awesome-copilot + dotnet-upgrade** | Proven migration patterns + automated upgrade | Package replacement recipes, startup/config/EF patterns |

**Rule:** Always use all three. HVE gives depth, AppMod gives objectivity, awesome-copilot + upgrade gives practical implementation patterns. Merge results from both awesome-copilot and the upgrade tool into the modernization plan.

---

## Phase-by-Phase Orchestration

### Phase 0: Precheck and Detect

**Tools:** `appmod-dotnet-install-appcat`, file system analysis

1. Ensure AppCAT is installed: `appmod-dotnet-install-appcat`.
2. Auto-detect source .NET version from `*.sln`, `*.csproj`, `packages.config`, `global.json`.
3. Identify app type (ASP.NET MVC, Web Forms, Web API, WPF, WinForms, Console).
4. Never hardcode or assume source version.

### Phase 1: Legacy Assessment

**Tools:** `@task-researcher`, `appmod-dotnet-run-assessment`
**Output:** `docs/01-legacy-assessment.md`

Run in parallel:
- HVE `task-researcher`: full architecture, dependency, business-rule inventory.
- AppMod assessment: `appmod-dotnet-run-assessment --project-path [legacyPath]`.
- awesome-copilot: baseline upgrade pathway patterns for detected source version.

Merge all three into a single assessment document containing:
- Application profile (type, framework, deployment model)
- Code inventory (controllers, services, repos, models, DI container, logging)
- Stored procedure analysis (inventory, business rules, SP → C# mapping)
- Dependency analysis (NuGet packages, CVEs, EOL, replacements)
- AppCAT compatibility report integration
- awesome-copilot upgrade pathway recommendation

### Phase 2: Security Baseline

**Tools:** `@sechek.security-scanner`, `appmod-dotnet-cve-check`
**Output:** `docs/02-security-baseline.md`

Run in parallel:
- sec-check: `@sechek.security-scanner` deep scan of legacy codebase.
- AppMod CVE check: `appmod-dotnet-cve-check --project-path [legacyPath] --include-transitive`.

Produce:
- Total findings by severity (Critical, High, Medium, Low)
- Overall security score (0-100)
- CVE details with CVSS scores
- Code-level issues (plaintext secrets, SQL injection, PII logging)
- Prioritized remediation list feeding into Phase 3

### Phase 3: Modernization Plan

**Tools:** `@task-planner`, awesome-copilot patterns, dotnet-upgrade tool
**Output:** `docs/03-modernization-plan.md`

**Critical rule:** Merge results from BOTH awesome-copilot patterns AND the upgrade tool into this plan.

1. Use `@task-planner` to create phased implementation plan.
2. Consult awesome-copilot `.NET upgrade patterns` for:
   - Package replacement matrix (e.g., Autofac → built-in DI, log4net → Serilog, EF6 → EF Core)
   - Startup modernization templates (Global.asax → Program.cs)
   - Configuration migration (Web.config → appsettings.json + User Secrets)
3. Run dotnet-upgrade analysis for automated upgrade recommendations.
4. Cross-reference AppMod assessment blockers from Phase 1.
5. Map which security findings each step resolves.

The generated plan must contain:
- Step-by-step migration sequence with estimated durations
- Security-fix mapping per step
- Risk mitigation checkpoints
- awesome-copilot patterns applied (explicitly listed)
- dotnet-upgrade recommendations applied (explicitly listed)
- Validation criteria per step

### Phase 4: Implementation — Track B (.NET 10 Microservices)

**Tools:** `@rpi-agent`, `appmod-dotnet-build-project`, awesome-copilot patterns
**Template:** `templates/dotnet-microservice-template/`
**Rules:** `.github/rules/microservice-rules.md`, `.github/rules/opa-rbac-rules.md`
**No dedicated output doc** — produces the modernized codebase under `modernized/`

1. Execute the plan from Phase 3 using `@rpi-agent`.
2. Decompose WebForms monolith into bounded-context microservices:
   - **Catalog Service** — product CRUD, search, categories
   - **Inventory Service** — stock levels, alerts, reservations
   - **Media Service** — image/asset storage and CDN
   - **Reporting Service** — analytics, audit logs, price history
3. For each microservice, scaffold from `templates/dotnet-microservice-template/`:
   - SDK-style project file targeting `net10.0`
   - Minimal hosting `Program.cs` with Serilog, Entra ID, RBAC+OPA, dual-provider EF Core
   - MassTransit wiring: Event Hubs for streaming, Service Bus for commands
   - OpenTelemetry → Azure Monitor (traces, metrics, logs)
   - Health checks (`/healthz`, `/ready`)
4. Implement 3-layer authorization per `.github/rules/opa-rbac-rules.md`:
   - Layer 1: Azure RBAC (subscription-level)
   - Layer 2: ASP.NET Core policies (CatalogAdmin, InventoryManager, Reader, SystemService)
   - Layer 3: OPA sidecar with Rego policies (brand-scoped fine-grained access)
5. Wire event-driven communication:
   - Event Hubs: CatalogItemChanged, InventoryStockAlert, PriceHistoryRecorded
   - Service Bus: ProcessInventoryReservation, GenerateReport commands
6. Validate build: `appmod-dotnet-build-project --project-path modernized/src/[ServiceName]`.

### Phase 4B: Database Migration — Track A (SQL Server → PostgreSQL + Triggers)

**Tools:** `mssql_connect`, `mssql_list_tables`, `mssql_run_query`, `pgsql_migration_show_report`, EF Core Migrations
**Output:** `docs/04b-database-migration.md`

1. Inspect source SQL Server schema using MSSQL Extension tools.
2. Migrate SQL triggers to .NET domain events:
   - `trg_CatalogItem_AuditLog` → `CatalogItemChangedEvent` + `AuditLogConsumer`
   - `trg_Inventory_StockAlert` → `StockLevelChangedEvent` + `StockAlertConsumer`
   - `trg_CatalogItem_PriceHistory` → `PriceChangedEvent` + `PriceHistoryConsumer`
3. Translate stored procedures to PL/pgSQL functions (migration intermediate).
4. Document all T-SQL → PL/pgSQL syntax differences (variable declaration, error handling, temp tables, transaction control, string functions, date functions, identity columns, and more).
5. Add `Npgsql.EntityFrameworkCore.PostgreSQL` package for dual DB provider support.
6. Update `Program.cs` with conditional `UseSqlServer()` / `UseNpgsql()` based on `DatabaseProvider` config.
7. Create `appsettings.PostgreSQL.json` with Azure PG Flexible Server + Entra ID passwordless auth.
8. Generate pgLoader configuration for production data migration.
9. Produce labeled mapping table (T-SQL triggers → domain events → consumers) with Mermaid diagrams.
10. Define three verification methods: MSSQL Extension baseline, EF Core migration DDL comparison, unit test pass on both providers.

### Phase 4C: Kotlin BFF — Track C

**Template:** `templates/kotlin-bff-template/`
**Rules:** `.github/rules/kotlin-bff-rules.md`, `.github/rules/bff-rules.md`
**No dedicated output doc** — produces BFF codebase

1. Scaffold from `templates/kotlin-bff-template/` (Ktor 3.x, Kotlin 2.0, JDK 21).
2. Wire gRPC clients to .NET microservices (Catalog, Inventory).
3. Implement BFF aggregation routes:
   - `/api/v1/catalog` — aggregates product data + inventory counts
   - `/api/v1/inventory/{id}` — real-time stock with circuit breaker
   - `/health` — composite health (self + downstream services)
4. Integrate MSAL4J for Entra ID Bearer token validation and on-behalf-of flow.
5. Configure Resilience4j circuit breakers per downstream service.
6. Add OpenTelemetry SDK for distributed tracing (correlates with .NET services).
7. Build and verify: `./gradlew build` + Docker build.

### Phase 4D: React BFF — Track D

**Template:** `templates/react-bff-template/`
**Rules:** `.github/rules/react-bff-rules.md`, `.github/rules/bff-rules.md`
**No dedicated output doc** — produces BFF codebase

1. Scaffold from `templates/react-bff-template/` (Next.js 15, React 19, TypeScript strict).
2. Implement Server Components as BFF layer:
   - `catalog/page.tsx` — server-side data fetching with ISR (60s revalidation)
   - `api/catalog/route.ts` — API Route aggregation with `AbortSignal.timeout`
3. Integrate MSAL.js v2 with sessionStorage token cache via `msal-provider.tsx`.
4. Configure CSP + security headers in `next.config.mjs`.
5. Style with Tailwind CSS + `globals.css` design tokens.
6. Build and verify: `npm run build` + Docker build.

### Phase 5: Security Revalidation (Cross-Track)

**Tools:** `@sechek.security-scanner`, `appmod-dotnet-cve-check`
**Output:** `docs/05-security-comparison.md`

1. Re-run sec-check on `modernized/` folder (all microservices).
2. Scan Kotlin BFF dependencies (`build.gradle.kts` + transitive JVM deps).
3. Scan React BFF dependencies (`package.json` + `npm audit`).
4. Re-run `appmod-dotnet-cve-check --project-path modernized/src/[ServiceName] --compare-to [legacyPath]`.
5. Produce cross-track before/after delta:
   - Per-track finding count reduction
   - Severity breakdown comparison (8 metrics: NuGet CVEs, secrets, SQL injection, auth, XSS, CORS, OTEL, OPA)
   - Overall score improvement
   - Residual risk list per track

### Phase 6: Test Coverage and Build Validation (All Tracks)

**Tools:** `appmod-dotnet-run-test`, `appmod-dotnet-build-project`
**No dedicated output doc** — test results are evidence in the modernized project

1. Build all .NET microservices: `appmod-dotnet-build-project --project-path modernized/src/[ServiceName]`.
2. Run tests: `appmod-dotnet-run-test --project-path modernized/tests/[ServiceName].Tests --coverage`.
3. Build Kotlin BFF: `./gradlew build` (includes unit tests).
4. Build React BFF: `npm run build` + `npm test`.
5. Validate:
   - All builds succeed with zero errors
   - All business-rule tests pass (especially trigger → domain event logic)
   - Coverage meets threshold (>80% on business logic)

### Phase 7: Architecture Documentation (Cross-Track)

**Tools:** `@rpi-agent`, Mermaid diagram generation
**Output:** `docs/07-architecture-documentation.md`

Generate:
- Before/after architecture comparison diagrams (monolith → microservices + BFFs)
- Microservice decomposition diagram (4 bounded contexts + event bus)
- BFF aggregation flow (Kotlin → gRPC → services, React → REST → services)
- Trigger → domain event migration flowchart
- Data flow sequence diagrams (sync EF6 → async Event Hubs/Service Bus)
- .NET Aspire orchestration topology
- 3-layer authorization flow diagram (Azure RBAC → ASP.NET policies → OPA)
- Dependency graph comparison
- Security posture comparison diagram

### Phase 8: Deployment Planning (All Tracks)

**Tools:** `@pm-migration-agent`
**Output:** `docs/08-deployment-plan.md`

Generate:
- Per-service deployment table (4 .NET microservices + Kotlin BFF + React BFF + OPA sidecar)
- Container Apps vs AKS comparison with Mermaid architecture diagrams
- .NET Aspire orchestration for local development
- Event Hubs + Service Bus infrastructure provisioning
- PostgreSQL Flexible Server + Entra ID passwordless auth
- Decision matrix comparing deployment options
- Migration Gantt chart (sprint-by-sprint across all tracks)
- Cost estimates per option
- Recommendation: Container Apps as starting point, with AKS evolution path

---

## Output Contract

Running this skill produces exactly these result files in `docs/`:

| File | Phase | Content |
|---|---|---|
| `docs/01-legacy-assessment.md` | 1 | Combined HVE + AppMod + awesome-copilot assessment |
| `docs/02-security-baseline.md` | 2 | Baseline security evidence |
| `docs/03-modernization-plan.md` | 3 | Plan merging awesome-copilot + upgrade tool + security fixes |
| `docs/04b-database-migration.md` | 4B | SQL Server → PostgreSQL migration evidence with SP mapping, Mermaid diagrams, verification methods |
| `docs/05-security-comparison.md` | 5 | Before/after security delta |
| `docs/07-architecture-documentation.md` | 7 | Architecture diagrams |
| `docs/08-deployment-plan.md` | 8 | Deployment recommendation |

No action/orchestration content goes in `docs/`. All orchestration lives in this skill, the agents, and the prompt.

---

## Quality Gates

| Gate | Criterion | Tool |
|---|---|---|
| Assessment complete | All triggers/SPs mapped, all deps analyzed | `appmod-dotnet-run-assessment` |
| Security baseline | Score established, all CVEs documented | `appmod-dotnet-cve-check` + sec-check |
| Plan complete | awesome-copilot + upgrade tool results merged, 4 tracks planned | `@task-planner` |
| Microservices build | Zero compile errors on `net10.0` for all 4 services | `appmod-dotnet-build-project` |
| DB migration documented | Trigger → domain event mapping, PL/pgSQL translations, dual provider | `mssql_*` + `pgsql_*` tools |
| Kotlin BFF builds | `./gradlew build` passes, Docker image builds | Gradle + Docker |
| React BFF builds | `npm run build` passes, Docker image builds | npm + Docker |
| Tests pass | All business-rule tests green across all tracks | `appmod-dotnet-run-test` |
| Cross-track security | No critical CVEs in any track, score > 85 | `appmod-dotnet-cve-check` + sec-check |
| Docs complete | All 7 result docs generated | file check |
| Aspire orchestration | All services start via `dotnet run` in AppHost | .NET Aspire |

---

## Reusable Customer Prompt

> "Apply the `dotnet10-modernization-customer` skill to `[legacyPath]`. Detect source framework version automatically, run phases 1-8, target `net10.0`, and generate all result docs with security and build evidence. Use awesome-copilot patterns and the upgrade tool together, merging both into the modernization plan."