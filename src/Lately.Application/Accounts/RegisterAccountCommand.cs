namespace Lately.Application.Accounts;

public sealed record RegisterAccountCommand(
    string? Email,
    string? Password,
    string? DisplayName,
    string? Handle);
