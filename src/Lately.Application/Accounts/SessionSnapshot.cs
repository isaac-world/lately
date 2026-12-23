namespace Lately.Application.Accounts;

public sealed record SessionSnapshot(
    Guid UserId,
    string DisplayName,
    string Handle);
