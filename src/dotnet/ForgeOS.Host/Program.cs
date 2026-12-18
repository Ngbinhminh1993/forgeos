using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;                     

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Postgres")!);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("forgeos-host"))
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddOtlpExporter());

// ⬅️ NEW: the card reader
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.Authority = builder.Configuration["Auth:Authority"];
        o.Audience = builder.Configuration["Auth:Audience"];
        o.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        o.MapInboundClaims = false;
    });
builder.Services.AddAuthorization();


var app = builder.Build();

app.UseAuthentication();   // ⬅️ NEW: read the card
app.UseAuthorization();    // ⬅️ NEW: is the card enough?

app.MapGet("/", (ILogger<Program> logger) =>
{
    logger.LogInformation("Home page called by {Client}", "browser");
    return "Hello World!";
});

app.MapHealthChecks("/health");

// ⬅️ NEW: a door that needs a card
app.MapGet("/me", (ClaimsPrincipal user) => new
{
    Username = user.FindFirst("preferred_username")?.Value,
    Email = user.FindFirst("email")?.Value
}).RequireAuthorization();

app.Run();
