using Lately.Application.Accounts;

namespace Lately.Api.Accounts;

public static class AccountEndpoints
{
    public const string AcceptedMessage =
        "If those details can be used, the account is ready.";

    public const string HandleTakenMessage =
        "That handle is already taken. Choose another handle.";

    public const string InvalidCredentialsMessage =
        "Email or password is incorrect.";

    public const string NotSignedInMessage = "Not signed in.";

    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/v1/accounts", RegisterAsync);
        endpoints.MapPost("/api/v1/session", SignInAsync);
        endpoints.MapGet("/api/v1/session", GetSessionAsync);
        endpoints.MapDelete("/api/v1/session", SignOutAsync);
        return endpoints;
    }

    private static async Task<IResult> RegisterAsync(
        RegisterAccountRequest request,
        IAccountRegistration registration,
        CancellationToken cancellationToken)
    {
        var result = await registration.RegisterAsync(
            new RegisterAccountCommand(
                request.Email,
                request.Password,
                request.DisplayName,
                request.Handle),
            cancellationToken);

        return result.Status switch
        {
            RegisterAccountStatus.Accepted => Results.Json(
                new { message = AcceptedMessage },
                statusCode: StatusCodes.Status202Accepted),
            RegisterAccountStatus.HandleTaken => Results.Conflict(
                new { error = HandleTakenMessage }),
            RegisterAccountStatus.Invalid => Results.ValidationProblem(
                result.Errors,
                title: "Check the form and try again."),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static async Task<IResult> SignInAsync(
        SignInRequest request,
        IAccountSession session,
        CancellationToken cancellationToken)
    {
        var result = await session.SignInAsync(
            new SignInCommand(request.Email, request.Password),
            cancellationToken);

        return result.Status switch
        {
            SignInStatus.Succeeded => Results.Ok(ToResponse(result.Session!)),
            SignInStatus.InvalidCredentials => Results.Json(
                new { error = InvalidCredentialsMessage },
                statusCode: StatusCodes.Status401Unauthorized),
            SignInStatus.Invalid => Results.ValidationProblem(
                result.Errors,
                title: "Check the form and try again."),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError),
        };
    }

    private static async Task<IResult> GetSessionAsync(
        IAccountSession session,
        CancellationToken cancellationToken)
    {
        var current = await session.GetCurrentAsync(cancellationToken);
        if (current is null)
        {
            return Results.Json(
                new { error = NotSignedInMessage },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Results.Ok(ToResponse(current));
    }

    private static async Task<IResult> SignOutAsync(
        IAccountSession session,
        CancellationToken cancellationToken)
    {
        await session.SignOutAsync(cancellationToken);
        return Results.NoContent();
    }

    private static object ToResponse(SessionSnapshot session) =>
        new
        {
            userId = session.UserId,
            displayName = session.DisplayName,
            handle = session.Handle,
        };
}
