using Lately.Api.Accounts;
using Lately.Api.Follows;
using Lately.Api.Profiles;
using Lately.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddHealthChecks();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "LocalWeb",
        policy => policy
            .WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("LocalWeb");
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapGet("/api/v1/health", () => Results.Ok(new { status = "ok" }));
app.MapAccountEndpoints();
app.MapProfileEndpoints();
app.MapFollowEndpoints();

app.Run();

// Public so the test host can construct the application.
public partial class Program
{
}
