namespace Lately.Application.Accounts;

public enum SignInStatus
{
    Succeeded,
    InvalidCredentials,
    Invalid,
}

public sealed record SignInResult(
    SignInStatus Status,
    SessionSnapshot? Session,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public static SignInResult Succeeded(SessionSnapshot session) =>
        new(SignInStatus.Succeeded, session, EmptyErrors);

    public static SignInResult InvalidCredentials() =>
        new(SignInStatus.InvalidCredentials, null, EmptyErrors);

    public static SignInResult Invalid(IReadOnlyDictionary<string, string[]> errors) =>
        new(SignInStatus.Invalid, null, errors);

    private static readonly IReadOnlyDictionary<string, string[]> EmptyErrors =
        new Dictionary<string, string[]>();
}
