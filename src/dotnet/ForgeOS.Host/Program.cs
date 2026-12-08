var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Postgres")!);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();

var app = builder.Build();

app.MapGet("/", (ILogger<Program> logger) =>
{
    logger.LogInformation("Home page called by {Client}", "browser");
    return "Hello World!";
});

app.MapHealthChecks("/health");

app.Run();
