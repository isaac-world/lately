using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Lately.Api.Accounts;
using Lately.Api.Follows;
using Lately.Api.Profiles;
using Lately.Domain.Profiles;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Lately.Api.Tests;

[Collection(PostgresCollection.Name)]
public class FollowEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly PostgresFixture _postgres;

    public FollowEndpointTests(PostgresFixture postgres)
    {
        _postgres = postgres;
    }

    [Fact]
    public async Task Follow_returns_401_when_signed_out()
    {
        using var client = CreateClient();

        var response = await client.PutAsync("/api/v1/follows/ada", content: null);
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload.Error);
    }

    [Fact]
    public async Task Unfollow_returns_401_when_signed_out()
    {
        using var client = CreateClient();

        var response = await client.DeleteAsync("/api/v1/follows/ada");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload.Error);
    }

    [Fact]
    public async Task List_following_returns_401_when_signed_out()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("/api/v1/follows");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload.Error);
    }

    [Fact]
    public async Task Get_profile_by_handle_returns_401_when_signed_out()
    {
        var owner = await RegisterAsync();
        using var client = CreateClient();

        var response = await client.GetAsync($"/api/v1/profiles/{owner.Handle}");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(AccountEndpoints.NotSignedInMessage, payload.Error);
    }

    [Fact]
    public async Task Follow_adds_the_target_to_the_following_list()
    {
        var follower = await RegisterAndSignInAsync();
        var followed = await RegisterAsync();
        using var client = follower.Client;

        var follow = await client.PutAsync($"/api/v1/follows/{followed.Handle}", content: null);
        var following = await ReadFollowingAsync(await client.GetAsync("/api/v1/follows"));

        Assert.Equal(HttpStatusCode.NoContent, follow.StatusCode);
        var match = Assert.Single(following);
        Assert.Equal(followed.Handle, match.Handle);
        Assert.Equal(followed.DisplayName, match.DisplayName);
    }

    [Fact]
    public async Task Follow_is_idempotent()
    {
        var follower = await RegisterAndSignInAsync();
        var followed = await RegisterAsync();
        using var client = follower.Client;

        var first = await client.PutAsync($"/api/v1/follows/{followed.Handle}", content: null);
        var second = await client.PutAsync($"/api/v1/follows/{followed.Handle.ToUpperInvariant()}", content: null);
        var following = await ReadFollowingAsync(await client.GetAsync("/api/v1/follows"));

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
        Assert.Single(following);
    }

    [Fact]
    public async Task Unfollow_removes_the_target_from_the_following_list()
    {
        var follower = await RegisterAndSignInAsync();
        var followed = await RegisterAsync();
        using var client = follower.Client;

        var follow = await client.PutAsync($"/api/v1/follows/{followed.Handle}", content: null);
        Assert.Equal(HttpStatusCode.NoContent, follow.StatusCode);

        var unfollow = await client.DeleteAsync($"/api/v1/follows/{followed.Handle}");
        var following = await ReadFollowingAsync(await client.GetAsync("/api/v1/follows"));

        Assert.Equal(HttpStatusCode.NoContent, unfollow.StatusCode);
        Assert.Empty(following);
    }

    [Fact]
    public async Task Unfollow_is_idempotent()
    {
        var follower = await RegisterAndSignInAsync();
        var followed = await RegisterAsync();
        using var client = follower.Client;

        var first = await client.DeleteAsync($"/api/v1/follows/{followed.Handle}");
        var second = await client.DeleteAsync($"/api/v1/follows/{followed.Handle}");
        var following = await ReadFollowingAsync(await client.GetAsync("/api/v1/follows"));

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
        Assert.Empty(following);
    }

    [Fact]
    public async Task Follow_returns_400_for_self_follow()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.PutAsync($"/api/v1/follows/{account.Handle}", content: null);
        var payload = await ReadErrorAsync(response);
        var following = await ReadFollowingAsync(await client.GetAsync("/api/v1/follows"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(FollowEndpoints.SelfFollowMessage, payload.Error);
        Assert.Empty(following);
    }

    [Fact]
    public async Task Follow_returns_404_for_an_unknown_handle()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.PutAsync("/api/v1/follows/missinghandle", content: null);
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ProfileEndpoints.ProfileNotFoundMessage, payload.Error);
    }

    [Fact]
    public async Task Unfollow_returns_404_for_an_unknown_handle()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.DeleteAsync("/api/v1/follows/missinghandle");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ProfileEndpoints.ProfileNotFoundMessage, payload.Error);
    }

    [Fact]
    public async Task Owner_can_view_their_own_profile_by_handle()
    {
        var owner = await RegisterAndSignInAsync();
        using var client = owner.Client;

        var response = await client.GetAsync($"/api/v1/profiles/{owner.Handle}");
        var profile = await ReadProfileAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(owner.Handle, profile.Handle);
        Assert.Equal(owner.DisplayName, profile.DisplayName);
    }

    [Fact]
    public async Task Follower_can_view_a_followed_profile()
    {
        var follower = await RegisterAndSignInAsync();
        var owner = await RegisterAsync();
        using var client = follower.Client;

        var follow = await client.PutAsync($"/api/v1/follows/{owner.Handle}", content: null);
        Assert.Equal(HttpStatusCode.NoContent, follow.StatusCode);

        var response = await client.GetAsync($"/api/v1/profiles/{owner.Handle}");
        var profile = await ReadProfileAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(owner.Handle, profile.Handle);
        Assert.Equal(owner.DisplayName, profile.DisplayName);
    }

    [Fact]
    public async Task Non_follower_cannot_view_a_profile()
    {
        var viewer = await RegisterAndSignInAsync();
        var owner = await RegisterAsync();
        using var client = viewer.Client;

        var response = await client.GetAsync($"/api/v1/profiles/{owner.Handle}");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(FollowEndpoints.ProfileForbiddenMessage, payload.Error);
    }

    [Fact]
    public async Task Unfollow_revokes_profile_visibility()
    {
        var follower = await RegisterAndSignInAsync();
        var owner = await RegisterAsync();
        using var client = follower.Client;

        var follow = await client.PutAsync($"/api/v1/follows/{owner.Handle}", content: null);
        Assert.Equal(HttpStatusCode.NoContent, follow.StatusCode);

        var visible = await client.GetAsync($"/api/v1/profiles/{owner.Handle}");
        Assert.Equal(HttpStatusCode.OK, visible.StatusCode);

        var unfollow = await client.DeleteAsync($"/api/v1/follows/{owner.Handle}");
        Assert.Equal(HttpStatusCode.NoContent, unfollow.StatusCode);

        var hidden = await client.GetAsync($"/api/v1/profiles/{owner.Handle}");
        var payload = await ReadErrorAsync(hidden);

        Assert.Equal(HttpStatusCode.Forbidden, hidden.StatusCode);
        Assert.Equal(FollowEndpoints.ProfileForbiddenMessage, payload.Error);
    }

    [Fact]
    public async Task Get_profile_by_handle_returns_404_for_an_unknown_handle()
    {
        var account = await RegisterAndSignInAsync();
        using var client = account.Client;

        var response = await client.GetAsync("/api/v1/profiles/missinghandle");
        var payload = await ReadErrorAsync(response);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ProfileEndpoints.ProfileNotFoundMessage, payload.Error);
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
        var email = UniqueEmail("follow");
        var handle = UniqueHandle("follow");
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

    private static async Task<ProfileResponse> ReadProfileAsync(HttpResponseMessage response)
    {
        var payload = await response.Content.ReadFromJsonAsync<ProfileResponse>(JsonOptions);
        Assert.NotNull(payload);
        return payload;
    }

    private static async Task<FollowingResponse[]> ReadFollowingAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<FollowingResponse[]>(JsonOptions);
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

    private sealed record FollowingResponse(string Handle, string DisplayName);

    private sealed record ErrorResponse(string Error);
}
