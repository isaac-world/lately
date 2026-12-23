namespace Lately.Api.Accounts;

public sealed record RegisterAccountRequest(
    string? Email,
    string? Password,
    string? DisplayName,
    string? Handle);
