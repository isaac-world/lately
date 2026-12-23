using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Lately.Api.Accounts;
using Lately.Domain.Profiles;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Lately.Api.Tests;

[Collection(PostgresCollection.Name)]
public class AccountSessionTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly PostgresFixture _postgres;

    public AccountSessionTests(PostgresFixture postgres)
    {
        _postgres = postgres;
    }

    [Fact]
    public async Task Post_session_signs_in_with_email_and_password()
    {
        var account = await RegisterAsync();
        using var client = CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = account.Email, password = account.Password });
        var session = await ReadSessionAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(account.DisplayName, session.DisplayName);
        Assert.Equal(account.Handle, session.Handle);
        Assert.NotEqual(Guid.Empty, session.UserId);

        var cookie = Assert.Single(ReadAuthCookies(response));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_session_returns_the_same_401_for_wrong_password_and_unknown_email()
    {
        var account = await RegisterAsync();
        using var client = CreateClient();

        var wrongPassword = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = account.Email, password = "WrongPass1" });
        var unknownEmail = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = UniqueEmail("missing"), password = "ValidPass1" });

        var wrongPasswordBody = await wrongPassword.Content.ReadAsStringAsync();
        var unknownEmailBody = await unknownEmail.Content.ReadAsStringAsync();
        var wrongPasswordError = JsonSerializer.Deserialize<ErrorResponse>(wrongPasswordBody, JsonOptions);
        var unknownEmailError = JsonSerializer.Deserialize<ErrorResponse>(unknownEmailBody, JsonOptions);

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(wrongPassword.StatusCode, unknownEmail.StatusCode);
        Assert.Equal(AccountEndpoints.InvalidCredentialsMessage, wrongPasswordError?.Error);
        Assert.Equal(wrongPasswordError?.Error, unknownEmailError?.Error);
        Assert.Equal(wrongPasswordBody, unknownEmailBody);
        Assert.DoesNotContain("exist", wrongPasswordBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("found", unknownEmailBody, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(account.Email, unknownEmailBody, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(ReadAuthCookies(wrongPassword));
        Assert.Empty(ReadAuthCookies(unknownEmail));
    }

    [Fact]
    public async Task Get_session_returns_401_when_signed_out()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("/api/v1/session");
        var body = await response.Content.ReadAsStringAsync();
        var payload = JsonSerializer.Deserialize<ErrorResponse>(body, JsonOptions);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload?.Error);
    }

    [Fact]
    public async Task Get_session_returns_the_signed_in_identity()
    {
        var account = await RegisterAsync();
        using var client = CreateClient();

        var signIn = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = account.Email, password = account.Password });
        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);

        var response = await client.GetAsync("/api/v1/session");
        var session = await ReadSessionAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(account.DisplayName, session.DisplayName);
        Assert.Equal(account.Handle, session.Handle);
    }

    [Fact]
    public async Task Delete_session_signs_out()
    {
        var account = await RegisterAsync();
        using var client = CreateClient();

        var signIn = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = account.Email, password = account.Password });
        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);

        var signOut = await client.DeleteAsync("/api/v1/session");
        Assert.Equal(HttpStatusCode.NoContent, signOut.StatusCode);

        var current = await client.GetAsync("/api/v1/session");
        Assert.Equal(HttpStatusCode.Unauthorized, current.StatusCode);
    }

    [Fact]
    public async Task Post_session_returns_validation_errors_for_missing_fields()
    {
        using var client = CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = "", password = "" });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("email", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("password", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("incorrect", body, StringComparison.OrdinalIgnoreCase);
    }

    private HttpClient CreateClient()
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting(
                "ConnectionStrings:DefaultConnection",
                TestConnectionString(_postgres.ConnectionString));
        });

        return factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
        });
    }

    private async Task<RegisteredAccount> RegisterAsync()
    {
        using var client = CreateClient();
        var email = UniqueEmail("signin");
        var handle = UniqueHandle("signin");
        const string password = "ValidPass1";
        const string displayName = "Ada Lovelace";

        var response = await client.PostAsJsonAsync(
            "/api/v1/accounts",
            new { email, password, displayName, handle });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        return new RegisteredAccount(email, password, displayName, handle);
    }

    private static async Task<SessionResponse> ReadSessionAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadFromJsonAsync<SessionResponse>(JsonOptions);
        Assert.NotNull(payload);
        return payload;
    }

    private static IReadOnlyList<string> ReadAuthCookies(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Set-Cookie", out var cookies))
        {
            return [];
        }

        return cookies
            .Where(cookie => cookie.StartsWith("Lately.Auth=", StringComparison.OrdinalIgnoreCase))
            .ToArray();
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

    private sealed record RegisteredAccount(
        string Email,
        string Password,
        string DisplayName,
        string Handle);

    private sealed record SessionResponse(Guid UserId, string DisplayName, string Handle);

    private sealed record ErrorResponse(string Error);
}
