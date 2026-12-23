namespace Lately.Application.Accounts;

public enum RegisterAccountStatus
{
    Accepted,
    Invalid,
    HandleTaken,
}

public sealed record RegisterAccountResult(
    RegisterAccountStatus Status,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public static RegisterAccountResult Accepted() =>
        new(RegisterAccountStatus.Accepted, EmptyErrors);

    public static RegisterAccountResult Invalid(IReadOnlyDictionary<string, string[]> errors) =>
        new(RegisterAccountStatus.Invalid, errors);

    public static RegisterAccountResult HandleTaken() =>
        new(RegisterAccountStatus.HandleTaken, EmptyErrors);

    private static readonly IReadOnlyDictionary<string, string[]> EmptyErrors =
        new Dictionary<string, string[]>();
}
