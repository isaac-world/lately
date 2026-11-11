using Lately.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapGet("/api/v1/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Public so the test host can construct the application.
public partial class Program
{
}
