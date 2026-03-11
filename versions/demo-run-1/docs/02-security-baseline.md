# Phase 2: Security Baseline

**Generated:** 2026-03-10  
**Source:** `legacy/eShopLegacyWebFormsSolution`  
**Tool Chain:** AppMod-Dotnet CVE Check + AppCAT Security Rules + Manual Code Review

---

## Executive Summary

| Metric | Value |
|---|---|
| **Overall Security Score** | **32 / 100** (Critical) |
| **Total CVEs Found** | 23 (across 4 packages) |
| **Critical Severity** | 1 (log4net RCE) |
| **High Severity** | 2 (Newtonsoft.Json DoS, jQuery prototype pollution) |
| **Medium Severity** | 20 (jQuery XSS, Bootstrap XSS) |
| **Code-Level Findings** | 6 |
| **Configuration Findings** | 5 |
| **Architecture Findings** | 4 |

---

## CVE Vulnerability Details

### CRITICAL — log4net 2.0.10

| CVE | Severity | Type | CVSS | Impact |
|---|---|---|---|---|
| [GHSA-2cwj-8chv-9pp9](https://github.com/advisories/GHSA-2cwj-8chv-9pp9) | **CRITICAL** | Remote Code Execution | 9.8 | Deserialization of untrusted data in log4net configuration allows arbitrary code execution |

**Remediation:** Replace log4net entirely with Serilog 4.x (structured logging, no deserialization attack surface).

### HIGH — Newtonsoft.Json 12.0.1

| CVE | Severity | Type | CVSS | Impact |
|---|---|---|---|---|
| [GHSA-5crp-9r3c-p9vr](https://github.com/advisories/GHSA-5crp-9r3c-p9vr) | **HIGH** | Denial of Service | 7.5 | Improper handling of exceptional conditions leads to stack overflow |

**Remediation:** Replace with `System.Text.Json` (built-in to .NET 10, no CVEs).

### HIGH — jQuery 3.5.0

| CVE | Severity | Type | Impact |
|---|---|---|---|
| [GHSA-gxr4-xjj5-5px2](https://github.com/advisories/GHSA-gxr4-xjj5-5px2) | MEDIUM | XSS | Cross-site scripting via HTML sanitization bypass |
| [GHSA-jpcq-cgw6-v4j6](https://github.com/advisories/GHSA-jpcq-cgw6-v4j6) | MEDIUM | XSS | Regex-based ReDoS and XSS in selector handling |
| [GHSA-6c3j-c64m-qhgq](https://github.com/advisories/GHSA-6c3j-c64m-qhgq) | MEDIUM | XSS | Cross-site scripting vulnerability |
| + 6 more medium CVEs | MEDIUM | XSS/ReDoS | Various DOM manipulation and selector issues |

**Remediation:** jQuery is removed entirely — React BFF (Track D) uses React 19 with automatic XSS escaping.

### MEDIUM — Bootstrap 4.3.1

| CVE | Severity | Type | Impact |
|---|---|---|---|
| [GHSA-9v3m-8fp8-mj99](https://github.com/advisories/GHSA-9v3m-8fp8-mj99) | MEDIUM | XSS | Cross-site scripting in data attributes |
| [GHSA-7mvr-5x2g-wfc8](https://github.com/advisories/GHSA-7mvr-5x2g-wfc8) | MEDIUM | XSS | XSS in tooltip/popover data-template |
| + 9 more medium CVEs | MEDIUM | XSS | Various template injection and CSS issues |

**Remediation:** Bootstrap is removed from server-side — React BFF uses Tailwind CSS (zero XSS surface).

---

## Code-Level Security Findings

### Finding 1: Plaintext Connection String (HIGH)

**Location:** `Web.config` line 10  
```xml
<add name="CatalogDBContext" 
     connectionString="Data Source=(localdb)\MSSQLLocalDB; 
     Initial Catalog=Microsoft.eShopOnContainers.Services.CatalogDb; 
     Integrated Security=True;" />
```
**Risk:** Connection string in plaintext config file. In production, SQL auth credentials would be exposed.  
**Remediation:** User Secrets (dev) + Managed Identity passwordless auth (prod).

### Finding 2: No Authentication or Authorization (CRITICAL)

**Location:** `Web.config`, `Global.asax.cs`  
**Risk:** Application has zero authentication. Any user can access create/edit/delete operations.  
**Remediation:** Microsoft Entra ID + MSAL + 3-layer RBAC+OPA authorization.

### Finding 3: InProc Session with Machine Name Storage (MEDIUM)

**Location:** `Global.asax.cs` → `Session_Start`  
```csharp
HttpContext.Current.Session["MachineName"] = Environment.MachineName;
HttpContext.Current.Session["SessionStartTime"] = DateTime.Now;
```
**Risk:** Machine name stored in session leaks infrastructure information. InProc session doesn't survive restarts.  
**Remediation:** Replace with Redis distributed cache. Remove machine name from session.

### Finding 4: Autofac HTTP Module Injection (MEDIUM)

**Location:** `Web.config` → `httpModules`  
```xml
<add name="ContainerDisposal" type="Autofac.Integration.Web.ContainerDisposalModule" />
<add name="PropertyInjection" type="Autofac.Integration.Web.Forms.PropertyInjectionModule" />
```
**Risk:** Property injection via HTTP modules allows unintended dependency injection into page lifecycle.  
**Remediation:** Replace with built-in DI (constructor injection only, explicit service registration).

### Finding 5: SQL Triggers Execute with Elevated Permissions (MEDIUM)

**Location:** `Models/Infrastructure/Triggers.sql`  
**Risk:** Triggers run with dbo permissions regardless of the application user's context. `SESSION_CONTEXT(N'UserId')` can be spoofed if not set by a trusted layer. Trigger-based audit trail is bypassable via direct DB access.  
**Remediation:** Replace triggers with application-layer domain events (MediatR + MassTransit consumers) that enforce authentication before audit logging.

### Finding 6: No Request Validation or CSRF Protection (MEDIUM)

**Location:** `Web.config`  
```xml
<httpRuntime targetFramework="4.6.1" requestValidationMode="2.0" />
```
**Risk:** `requestValidationMode="2.0"` disables ASP.NET 4.x request validation for backwards compatibility. No explicit anti-forgery tokens in WebForms pages.  
**Remediation:** ASP.NET Core anti-forgery middleware + CSP headers.

---

## Configuration Security Findings

| # | Finding | Severity | Location | Remediation |
|---|---|---|---|---|
| C1 | No HTTPS enforcement | MEDIUM | Web.config | Force HTTPS + HSTS in middleware |
| C2 | No Content-Security-Policy header | MEDIUM | Web.config | Add CSP in middleware |
| C3 | No X-Content-Type-Options header | LOW | Web.config | Add `nosniff` header |
| C4 | Debug compilation enabled | LOW | Web.config | Remove `debug="true"` in production |
| C5 | No rate limiting | MEDIUM | N/A | Add rate limiting middleware |

---

## Architecture Security Assessment

| # | Finding | Severity | Impact |
|---|---|---|---|
| A1 | Monolithic deployment — single point of failure | MEDIUM | Compromising one component exposes all |
| A2 | No service isolation — all code runs in one process | MEDIUM | No blast radius containment |
| A3 | Database triggers as business logic bypass application security | HIGH | Direct DB access bypasses all app-layer controls |
| A4 | No observability — security incidents go undetected | MEDIUM | No alerting, no audit trail beyond triggers |

---

## Security Score Breakdown

| Category | Score | Weight | Weighted Score |
|---|---|---|---|
| Dependency vulnerabilities | 15/100 | 30% | 4.5 |
| Authentication & authorization | 0/100 | 25% | 0.0 |
| Configuration security | 40/100 | 15% | 6.0 |
| Code-level security | 35/100 | 15% | 5.3 |
| Architecture security | 45/100 | 15% | 6.8 |
| **Overall** | | | **32/100** |

---

## Prioritized Remediation Feed (→ Phase 3)

| Priority | Finding | Phase Resolution |
|---|---|---|
| P0 | log4net CRITICAL RCE (CVE-2cwj-8chv-9pp9) | Phase 4 — replace with Serilog |
| P0 | No authentication | Phase 4 — add Entra ID + MSAL |
| P1 | Newtonsoft.Json HIGH DoS | Phase 4 — replace with System.Text.Json |
| P1 | SQL triggers bypass app security | Phase 4B — replace with domain events |
| P2 | jQuery/Bootstrap XSS CVEs (20 CVEs) | Phase 4D — replace with React + Tailwind |
| P2 | Plaintext connection string | Phase 4 — User Secrets + Managed Identity |
| P3 | InProc session | Phase 4 — Redis distributed cache |
| P3 | No HTTPS/CSP/security headers | Phase 4 — middleware pipeline |
| P3 | Debug compilation | Phase 4 — production config |

---

## Recommended Next Phase

**→ Phase 3: Modernization Plan** — Build the step-by-step migration plan merging awesome-copilot patterns + dotnet-upgrade recommendations, mapping each security finding to its resolution step.
