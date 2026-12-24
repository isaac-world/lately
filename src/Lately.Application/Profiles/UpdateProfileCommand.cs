namespace Lately.Application.Profiles;

public sealed record UpdateProfileCommand(
    string? DisplayName,
    string? Handle,
    string? Bio);
