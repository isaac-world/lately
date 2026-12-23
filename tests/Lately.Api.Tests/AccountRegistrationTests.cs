using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Lately.Api.Accounts;
using Lately.Domain.Profiles;
using Lately.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lately.Api.Tests;

[Collection(PostgresCollection.Name)]
public class AccountRegistrationTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly PostgresFixture _postgres;
    private readonly HttpClient _client;

    public AccountRegistrationTests(PostgresFixture postgres)
    {
        _postgres = postgres;
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting(
                "ConnectionStrings:DefaultConnection",
                TestConnectionString(postgres.ConnectionString));
        });
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_accounts_creates_user_and_profile()
    {
        var email = UniqueEmail("happy");
        var handle = UniqueHandle("happy");

        var response = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body(email, "ValidPass1", "Ada Lovelace", handle));
        var payload = await ReadMessageAsync(response);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal(AccountEndpoints.AcceptedMessage, payload.Message);

        await using var context = _postgres.CreateContext();
        var user = await context.Users
            .Include(candidate => candidate.Profile)
            .SingleAsync(candidate => candidate.Email == email);

        Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
        Assert.NotNull(user.Profile);
        Assert.Equal("Ada Lovelace", user.Profile.DisplayName);
        Assert.Equal(handle, user.Profile.Handle);

        using var scope = CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Lately.Domain.Users.User>>();
        Assert.True(await userManager.CheckPasswordAsync(user, "ValidPass1"));
    }

    [Fact]
    public async Task Post_accounts_returns_validation_errors()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body("not-an-email", "short", "", "x"));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("email", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("password", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("displayName", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("handle", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("already", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_accounts_does_not_reveal_a_duplicate_email()
    {
        var email = UniqueEmail("dup");
        var firstHandle = UniqueHandle("one");
        var secondHandle = UniqueHandle("two");

        var first = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body(email, "ValidPass1", "Ada", firstHandle));
        var firstPayload = await ReadMessageAsync(first);

        var second = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body(email, "OtherPass1", "Grace", secondHandle));
        var secondBody = await second.Content.ReadAsStringAsync();
        var secondPayload = JsonSerializer.Deserialize<MessageResponse>(secondBody, JsonOptions);

        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(first.StatusCode, second.StatusCode);
        Assert.Equal(firstPayload.Message, secondPayload?.Message);
        Assert.Equal(AccountEndpoints.AcceptedMessage, secondPayload?.Message);
        Assert.DoesNotContain("exist", secondBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("taken", secondBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("already", secondBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(email, secondBody, StringComparison.OrdinalIgnoreCase);

        await using var context = _postgres.CreateContext();
        Assert.Equal(1, await context.Users.CountAsync(user => user.Email == email));
        Assert.False(await context.Profiles.AnyAsync(profile => profile.Handle == secondHandle));
        var stored = await context.Users
            .Include(user => user.Profile)
            .SingleAsync(user => user.Email == email);
        Assert.Equal(firstHandle, stored.Profile?.Handle);
    }

    [Fact]
    public async Task Post_accounts_rejects_a_duplicate_handle()
    {
        var handle = UniqueHandle("same");

        var first = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body(UniqueEmail("h1"), "ValidPass1", "Ada", handle));
        var second = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body(UniqueEmail("h2"), "ValidPass1", "Grace", handle));
        var body = await second.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Contains(AccountEndpoints.HandleTakenMessage, body);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("ada-l")]
    [InlineData("ada l")]
    public async Task Post_accounts_rejects_handle_constraint_violations(string handle)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/accounts",
            Body(UniqueEmail("badh"), "ValidPass1", "Ada", handle));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("handle", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(
            $"{Profile.MinHandleLength} to {Profile.MaxHandleLength}",
            body,
            StringComparison.Ordinal);
    }

    private IServiceScope CreateScope()
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting(
                "ConnectionStrings:DefaultConnection",
                TestConnectionString(_postgres.ConnectionString));
        });
        return factory.Services.CreateScope();
    }

    private static object Body(string email, string password, string displayName, string handle) =>
        new { email, password, displayName, handle };

    private static async Task<MessageResponse> ReadMessageAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadFromJsonAsync<MessageResponse>(JsonOptions);
        Assert.NotNull(payload);
        return payload;
    }

    private static string TestConnectionString(string connectionString)
    {
        var builder = new Npgsql.NpgsqlConnectionStringBuilder(connectionString)
        {
            Database = PostgresFixture.DatabaseName,
        };
        return builder.ConnectionString;
    }

    private static string UniqueEmail(string prefix) =>
        $"{prefix}-{Guid.NewGuid():N}@example.com";

    private static string UniqueHandle(string prefix)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var handle = $"{prefix}{suffix}";
        return handle.Length <= Profile.MaxHandleLength
            ? handle
            : handle[..Profile.MaxHandleLength];
    }

    private sealed record MessageResponse(string Message);
}
