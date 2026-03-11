// =============================================================================
// InventoryService — Program.cs
// MIGRATION: Stock management extracted from WebForms monolith
// Handles: stock levels, reservations, restock alerts, stock-level domain events
// =============================================================================

using InventoryService.Data;
using InventoryService.Services;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using eShop.Shared.Authorization;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ── Logging ──
builder.Host.UseSerilog((context, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ServiceName", "InventoryService")
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"));

// ── Authentication ──
builder.Services.AddAuthentication()
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// ── Authorization (RBAC + OPA) ──
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("InventoryManager", policy => policy.RequireRole("InventoryManager"))
    .AddPolicy("Reader", policy => policy.RequireAuthenticatedUser())
    .AddPolicy("OpaAuthorized", policy =>
        policy.AddRequirements(new OpaAuthorizationRequirement()));

builder.Services.AddHttpClient("OPA", c =>
    c.BaseAddress = new Uri(builder.Configuration["Opa:Endpoint"] ?? "http://localhost:8181"));
builder.Services.AddSingleton<IAuthorizationHandler, OpaAuthorizationHandler>();

// ── Database (dual provider) ──
var dbProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "SqlServer";
var connectionString = builder.Configuration.GetConnectionString("InventoryDb")!;

builder.Services.AddDbContext<InventoryDbContext>(options =>
{
    if (dbProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure());
    else
        options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
});

// ── Services ──
builder.Services.AddScoped<IInventoryService, InventoryServiceImpl>();

// ── Messaging (MassTransit + Service Bus) ──
builder.Services.AddMassTransit(x =>
{
    x.AddConsumers(typeof(Program).Assembly);
    x.UsingAzureServiceBus((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("ServiceBus"));
        cfg.ConfigureEndpoints(context);
    });
});

// ── Observability (OpenTelemetry → Azure Monitor) ──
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

// ── Security headers ──
app.UseHttpsRedirection();
app.UseHsts();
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
