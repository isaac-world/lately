using Lately.Api.Accounts;
using Lately.Application.Profiles;

namespace Lately.Api.Profiles;

public static class ProfileEndpoints
{
    public const string HandleTakenMessage =
        "That handle is already taken. Choose another handle.";

    public const string ProfileNotFoundMessage = "Profile not found.";

    public static IEndpointRouteBuilder MapProfileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/profile", GetAsync);
        endpoints.MapPut("/api/v1/profile", UpdateAsync);
        return endpoints;
    }

    private static async Task<IResult> GetAsync(
        IProfileService profiles,
        CancellationToken cancellationToken)
    {
        var result = await profiles.GetCurrentAsync(cancellationToken);

        return result.Status switch
        {
            GetProfileStatus.Found => Results.Ok(ToResponse(result.Profile!)),
            GetProfileStatus.NotSignedIn => Results.Json(
                new { error = AccountEndpoints.NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            GetProfileStatus.NotFound => Results.Json(
                new { error = ProfileNotFoundMessage },
                statusCode: StatusCodes.Status404NotFound),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static async Task<IResult> UpdateAsync(
        UpdateProfileRequest request,
        IProfileService profiles,
        CancellationToken cancellationToken)
    {
        var result = await profiles.UpdateCurrentAsync(
            new UpdateProfileCommand(request.DisplayName, request.Handle, request.Bio),
            cancellationToken);

        return result.Status switch
        {
            UpdateProfileStatus.Saved => Results.Ok(ToResponse(result.Profile!)),
            UpdateProfileStatus.NotSignedIn => Results.Json(
                new { error = AccountEndpoints.NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            UpdateProfileStatus.HandleTaken => Results.Conflict(
                new { error = HandleTakenMessage }),
            UpdateProfileStatus.Invalid => Results.ValidationProblem(
                result.Errors,
                title: "Check the form and try again."),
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
