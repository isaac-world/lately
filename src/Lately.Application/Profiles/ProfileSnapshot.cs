namespace Lately.Application.Profiles;

public sealed record ProfileSnapshot(
    string DisplayName,
    string Handle,
    string? Bio,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
