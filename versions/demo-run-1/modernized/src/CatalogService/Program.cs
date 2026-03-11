// =============================================================================
// CatalogService — Program.cs
// MIGRATION: Global.asax.cs + Autofac modules → Minimal hosting with built-in DI
// SECURITY FIX: No auth → Entra ID + RBAC + OPA 3-layer authorization
// MIGRATION: log4net → Serilog | AppInsights → OpenTelemetry | EF6 → EF Core
// =============================================================================

using CatalogService.Data;
using CatalogService.Services;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using eShop.Shared.Authorization;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ── Logging (MIGRATION: log4net → Serilog structured logging) ──
builder.Host.UseSerilog((context, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ServiceName", "CatalogService")
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"));

// ── Authentication (SECURITY FIX: No auth → Entra ID JWT Bearer) ──
builder.Services.AddAuthentication()
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// ── Authorization (SECURITY FIX: Layer 2 RBAC policies + Layer 3 OPA) ──
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CatalogAdmin", policy => policy.RequireRole("CatalogAdmin"))
    .AddPolicy("Reader", policy => policy.RequireAuthenticatedUser())
    .AddPolicy("OpaAuthorized", policy =>
        policy.AddRequirements(new OpaAuthorizationRequirement()));

builder.Services.AddHttpClient("OPA", c =>
    c.BaseAddress = new Uri(builder.Configuration["Opa:Endpoint"] ?? "http://localhost:8181"));
builder.Services.AddSingleton<IAuthorizationHandler, OpaAuthorizationHandler>();

// ── Database (MIGRATION: EF6 CatalogDBContext → EF Core with dual provider) ──
var dbProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
var connectionString = builder.Configuration.GetConnectionString("CatalogDb")!;

builder.Services.AddDbContext<CatalogDbContext>(options =>
{
    if (dbProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure());
    else
        options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
});

// ── Services (MIGRATION: Autofac InstancePerLifetimeScope → built-in Scoped DI) ──
builder.Services.AddScoped<ICatalogService, CatalogServiceImpl>();

// ── Messaging (MIGRATION: No messaging → MassTransit + Azure Service Bus) ──
builder.Services.AddMassTransit(x =>
{
    x.AddConsumers(typeof(Program).Assembly);
    x.UsingAzureServiceBus((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("ServiceBus"));
        cfg.ConfigureEndpoints(context);
    });
});

// ── Observability (MIGRATION: Application Insights 2.9.1 → OpenTelemetry) ──
builder.Services.AddOpenTelemetry()
    .UseAzureMonitor(options =>
        options.ConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]);

// ── Health Checks ──
var healthBuilder = builder.Services.AddHealthChecks();
if (dbProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
    healthBuilder.AddNpgSql(connectionString, name: "postgresql");
else
    healthBuilder.AddSqlServer(connectionString, name: "sqlserver");

// ── API ──
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── Middleware (SECURITY FIX: Add HTTPS + security headers) ──
app.UseHttpsRedirection();
app.UseHsts();

// SECURITY FIX: Security headers (was: none)
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Content-Security-Policy"] = "default-src 'self'";
    await next();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseSerilogRequestLogging();

app.MapControllers();
app.MapHealthChecks("/healthz");
app.MapHealthChecks("/ready");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
