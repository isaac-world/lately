namespace Lately.Api.Profiles;

public sealed record UpdateProfileRequest(
    string? DisplayName,
    string? Handle,
    string? Bio);
