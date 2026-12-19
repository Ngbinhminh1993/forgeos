using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;
using ForgeOS.Host.Auth;
using Microsoft.AspNetCore.Authentication;

// ================================================================
// 1) SETUP: put all the parts in the toolbox (builder.Services)
// ================================================================
var builder = WebApplication.CreateBuilder(args);

// Health check: "is the app alive, and can it reach Postgres?" (/health)
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Postgres")!);

// Logs as JSON lines, so tools can search them by field
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();

// Tracing: every request becomes a trace, sent to Jaeger
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("forgeos-host"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddOtlpExporter());

// 🪪 The card reader (authentication = "WHO are you?")
// Every request may carry "Authorization: Bearer <token>".
// The reader checks the card was made by Keycloak and is still valid.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        // Who prints the cards. The reader downloads Keycloak's public keys
        // from here, to check the signature (the stamp) on each card.
        o.Authority = builder.Configuration["Auth:Authority"];

        // Who the card is for. A card without aud "forgeos-api" is refused.
        o.Audience = builder.Configuration["Auth:Audience"];

        // Keycloak runs on plain HTTP on the laptop, so allow that ONLY in Development.
        o.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        // Keep claim names exactly as Keycloak wrote them ("email", not a long Microsoft URL).
        o.MapInboundClaims = false;

        // Job titles are in claims called "role" (our translator below writes them).
        o.TokenValidationParameters.RoleClaimType = "role";
    });

// 🈯 The translator: Keycloak hides roles in realm_access.roles,
// this copies each one to a "role" claim that .NET understands.
builder.Services.AddSingleton<IClaimsTransformation, KeycloakRolesTransformation>();

// 🚪 Door rules (authorization = "are you ALLOWED here?")
// A policy is a named rule. Endpoints ask for the name, so the rule lives in one place.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.TenantAdmin, p => p.RequireRole("tenant-admin"));

// ================================================================
// 2) PIPELINE: the order every request walks through
// ================================================================
var app = builder.Build();

app.UseAuthentication();   // read the card (no card = anonymous, not an error yet)
app.UseAuthorization();    // check the door rule: no card -> 401, wrong job -> 403

// ================================================================
// 3) ENDPOINTS: the doors
// ================================================================

// Open door: anyone
app.MapGet("/", (ILogger<Program> logger) =>
{
    logger.LogInformation("Home page called by {Client}", "browser");
    return "Hello World!";
});

// Open door: health check for Docker / monitoring
app.MapHealthChecks("/health");

// Door that needs ANY valid card: shows what is written on your card
app.MapGet("/me", (ClaimsPrincipal user) => new
{
    Username = user.FindFirst("preferred_username")?.Value,
    Email = user.FindFirst("email")?.Value,
    Roles = user.FindAll("role").Select(c => c.Value)
}).RequireAuthorization();

// Door for admins only: no card -> 401, card without tenant-admin -> 403, admin -> 200
app.MapGet("/admin/ping", () => "Hello, admin").RequireAuthorization(Policies.TenantAdmin);

app.Run();
