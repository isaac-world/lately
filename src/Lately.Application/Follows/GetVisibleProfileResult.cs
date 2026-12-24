using Lately.Application.Profiles;

namespace Lately.Application.Follows;

public enum GetVisibleProfileStatus
{
    Found,
    NotSignedIn,
    NotFound,
    Forbidden,
}

public sealed record GetVisibleProfileResult(
    GetVisibleProfileStatus Status,
    ProfileSnapshot? Profile)
{
    public static GetVisibleProfileResult Found(ProfileSnapshot profile) =>
        new(GetVisibleProfileStatus.Found, profile);

    public static GetVisibleProfileResult NotSignedIn() =>
        new(GetVisibleProfileStatus.NotSignedIn, null);

    public static GetVisibleProfileResult NotFound() =>
        new(GetVisibleProfileStatus.NotFound, null);

    public static GetVisibleProfileResult Forbidden() =>
        new(GetVisibleProfileStatus.Forbidden, null);
}
