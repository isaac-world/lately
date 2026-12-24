using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Lately.Api.Accounts;
using Lately.Api.Profiles;
using Lately.Domain.Profiles;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;

namespace Lately.Api.Tests;

[Collection(PostgresCollection.Name)]
public class ProfileEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly PostgresFixture _postgres;

    public ProfileEndpointTests(PostgresFixture postgres)
    {
        _postgres = postgres;
    }

    [Fact]
    public async Task Get_profile_returns_401_when_signed_out()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("/api/v1/profile");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload.Error);
    }

    [Fact]
    public async Task Put_profile_returns_401_when_signed_out()
    {
        using var client = CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = "Ada", handle = "ada", bio = "Notes" });
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload.Error);
    }

    [Fact]
    public async Task Get_profile_returns_the_signed_in_profile()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.GetAsync("/api/v1/profile");
        var profile = await ReadProfileAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(account.DisplayName, profile.DisplayName);
        Assert.Equal(account.Handle, profile.Handle);
        Assert.Null(profile.Bio);
        Assert.NotEqual(default, profile.CreatedAt);
        Assert.Equal(profile.CreatedAt, profile.UpdatedAt);
    }

    [Fact]
    public async Task Put_profile_updates_display_name_handle_and_bio()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;
        var nextHandle = UniqueHandle("edit");

        var response = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = "  Ada L.  ", handle = $" {nextHandle.ToUpperInvariant()} ", bio = "  Notes  " });
        var profile = await ReadProfileAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Ada L.", profile.DisplayName);
        Assert.Equal(nextHandle, profile.Handle);
        Assert.Equal("Notes", profile.Bio);
        Assert.True(profile.UpdatedAt >= profile.CreatedAt);

        var loaded = await ReadProfileAsync(await client.GetAsync("/api/v1/profile"));
        Assert.Equal("Ada L.", loaded.DisplayName);
        Assert.Equal(nextHandle, loaded.Handle);
        Assert.Equal("Notes", loaded.Bio);

        var session = await client.GetFromJsonAsync<SessionResponse>("/api/v1/session", JsonOptions);
        Assert.Equal("Ada L.", session?.DisplayName);
        Assert.Equal(nextHandle, session?.Handle);
    }

    [Fact]
    public async Task Put_profile_clears_a_blank_bio()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var withBio = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = account.DisplayName, handle = account.Handle, bio = "Notes" });
        Assert.Equal(HttpStatusCode.OK, withBio.StatusCode);

        var cleared = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = account.DisplayName, handle = account.Handle, bio = "   " });
        var profile = await ReadProfileAsync(cleared);

        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Null(profile.Bio);
    }

    [Fact]
    public async Task Put_profile_keeps_the_owners_handle()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new
            {
                displayName = "Ada Byron",
                handle = account.Handle.ToUpperInvariant(),
                bio = (string?)null,
            });
        var profile = await ReadProfileAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Ada Byron", profile.DisplayName);
        Assert.Equal(account.Handle, profile.Handle);
    }

    [Fact]
    public async Task Put_profile_returns_409_when_the_handle_is_taken()
    {
        var owner = await RegisterAndSignInAsync();
        var other = await RegisterAsync();
        using var client = owner.Client;

        var response = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = owner.DisplayName, handle = other.Handle, bio = (string?)null });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(ProfileEndpoints.HandleTakenMessage, body);

        var loaded = await ReadProfileAsync(await client.GetAsync("/api/v1/profile"));
        Assert.Equal(owner.Handle, loaded.Handle);
    }

    [Fact]
    public async Task Put_profile_returns_400_for_invalid_fields()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = "", handle = "x", bio = new string('a', Profile.MaxBioLength + 1) });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("displayName", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("handle", body, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("bio", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_profile_returns_404_when_the_signed_in_user_has_no_profile()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;
        await DeleteProfileAsync(account.Handle);

        var response = await client.GetAsync("/api/v1/profile");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ProfileEndpoints.ProfileNotFoundMessage, payload.Error);
    }

    [Fact]
    public async Task Put_profile_creates_a_profile_when_none_exists()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;
        await DeleteProfileAsync(account.Handle);
        var handle = UniqueHandle("setup");

        var response = await client.PutAsJsonAsync(
            "/api/v1/profile",
            new { displayName = "Grace Hopper", handle, bio = "Compilers" });
        var profile = await ReadProfileAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Grace Hopper", profile.DisplayName);
        Assert.Equal(handle, profile.Handle);
        Assert.Equal("Compilers", profile.Bio);

        var loaded = await ReadProfileAsync(await client.GetAsync("/api/v1/profile"));
        Assert.Equal(handle, loaded.Handle);

        var sessionResponse = await client.GetAsync("/api/v1/session");
        var session = await sessionResponse.Content.ReadFromJsonAsync<SessionResponse>(JsonOptions);
        Assert.Equal(HttpStatusCode.OK, sessionResponse.StatusCode);
        Assert.Equal("Grace Hopper", session?.DisplayName);
        Assert.Equal(handle, session?.Handle);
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
        var email = UniqueEmail("profile");
        var handle = UniqueHandle("profile");
        const string password = "ValidPass1";
        const string displayName = "Ada Lovelace";

        var response = await client.PostAsJsonAsync(
            "/api/v1/accounts",
            new { email, password, displayName, handle });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        return new RegisteredAccount(email, password, displayName, handle, client);
    }

    private async Task<SignedInAccount> RegisterAndSignInAsync()
    {
        var registered = await RegisterAsync();
        var client = CreateClient();
        var signIn = await client.PostAsJsonAsync(
            "/api/v1/session",
            new { email = registered.Email, password = registered.Password });
        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
        registered.Client.Dispose();
        return new SignedInAccount(
            registered.Email,
            registered.Password,
            registered.DisplayName,
            registered.Handle,
            client);
    }

    private async Task DeleteProfileAsync(string handle)
    {
        await using var context = _postgres.CreateContext();
        var profile = await context.Profiles.SingleAsync(candidate => candidate.Handle == handle);
        context.Profiles.Remove(profile);
        await context.SaveChangesAsync();
    }

    private static async Task<ProfileResponse> ReadProfileAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadFromJsonAsync<ProfileResponse>(JsonOptions);
        Assert.NotNull(payload);
        return payload;
    }

    private static async Task<ErrorResponse> ReadErrorAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>(JsonOptions);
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

    private sealed record RegisteredAccount(
        string Email,
        string Password,
        string DisplayName,
        string Handle,
        HttpClient Client);

    private sealed record SignedInAccount(
        string Email,
        string Password,
        string DisplayName,
        string Handle,
        HttpClient Client);

    private sealed record ProfileResponse(
        string DisplayName,
        string Handle,
        string? Bio,
        DateTimeOffset CreatedAt,
        DateTimeOffset UpdatedAt);

    private sealed record SessionResponse(Guid UserId, string DisplayName, string Handle);

    private sealed record ErrorResponse(string Error);
}
