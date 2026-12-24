using Lately.Api.Accounts;
using Lately.Api.Profiles;
using Lately.Application.Follows;
using Lately.Application.Profiles;

namespace Lately.Api.Follows;

public static class FollowEndpoints
{
    public const string SelfFollowMessage = "You cannot follow yourself.";

    public const string ProfileForbiddenMessage =
        "This profile is only visible to followers.";

    public static IEndpointRouteBuilder MapFollowEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPut("/api/v1/follows/{handle}", FollowAsync);
        endpoints.MapDelete("/api/v1/follows/{handle}", UnfollowAsync);
        endpoints.MapGet("/api/v1/follows", ListFollowingAsync);
        endpoints.MapGet("/api/v1/profiles/{handle}", GetVisibleProfileAsync);
        return endpoints;
    }

    private static async Task<IResult> FollowAsync(
        string handle,
        IFollowService follows,
        CancellationToken cancellationToken)
    {
        var result = await follows.FollowAsync(handle, cancellationToken);

        return result.Status switch
        {
            FollowStatus.Followed => Results.NoContent(),
            FollowStatus.NotSignedIn => Results.Json(
                new { error = AccountEndpoints.NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            FollowStatus.UnknownHandle => Results.Json(
                new { error = ProfileEndpoints.ProfileNotFoundMessage },
                statusCode: StatusCodes.Status404NotFound),
            FollowStatus.SelfFollow => Results.Json(
                new { error = SelfFollowMessage },
                statusCode: StatusCodes.Status400BadRequest),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static async Task<IResult> UnfollowAsync(
        string handle,
        IFollowService follows,
        CancellationToken cancellationToken)
    {
        var result = await follows.UnfollowAsync(handle, cancellationToken);

        return result.Status switch
        {
            UnfollowStatus.Unfollowed => Results.NoContent(),
            UnfollowStatus.NotSignedIn => Results.Json(
                new { error = AccountEndpoints.NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            UnfollowStatus.UnknownHandle => Results.Json(
                new { error = ProfileEndpoints.ProfileNotFoundMessage },
                statusCode: StatusCodes.Status404NotFound),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static async Task<IResult> ListFollowingAsync(
        IFollowService follows,
        CancellationToken cancellationToken)
    {
        var result = await follows.ListFollowingAsync(cancellationToken);

        return result.Status switch
        {
            ListFollowingStatus.Found => Results.Ok(
                result.Following.Select(item => new
                {
                    handle = item.Handle,
                    displayName = item.DisplayName,
                })),
            ListFollowingStatus.NotSignedIn => Results.Json(
                new { error = AccountEndpoints.NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static async Task<IResult> GetVisibleProfileAsync(
        string handle,
        IFollowService follows,
        CancellationToken cancellationToken)
    {
        var result = await follows.GetVisibleProfileAsync(handle, cancellationToken);

        return result.Status switch
        {
            GetVisibleProfileStatus.Found => Results.Ok(ToResponse(result.Profile!)),
            GetVisibleProfileStatus.NotSignedIn => Results.Json(
                new { error = AccountEndpoints.NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            GetVisibleProfileStatus.NotFound => Results.Json(
                new { error = ProfileEndpoints.ProfileNotFoundMessage },
                statusCode: StatusCodes.Status404NotFound),
            GetVisibleProfileStatus.Forbidden => Results.Json(
                new { error = ProfileForbiddenMessage },
                statusCode: StatusCodes.Status403Forbidden),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static object ToResponse(ProfileSnapshot profile) =>
        new
        {
            displayName = profile.DisplayName,
            handle = profile.Handle,
            bio = profile.Bio,
            createdAt = profile.CreatedAt,
            updatedAt = profile.UpdatedAt,
        };
}
