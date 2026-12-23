using Lately.Application.Accounts;

namespace Lately.Api.Accounts;

public static class AccountEndpoints
{
    public const string AcceptedMessage =
        "If those details can be used, the account is ready.";

    public const string HandleTakenMessage =
        "That handle is already taken. Choose another handle.";

    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/v1/accounts", RegisterAsync);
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
}
