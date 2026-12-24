namespace Lately.Application.Profiles;

public enum GetProfileStatus
{
    Found,
    NotSignedIn,
    NotFound,
}

public sealed record GetProfileResult(
    GetProfileStatus Status,
    ProfileSnapshot? Profile)
{
    public static GetProfileResult Found(ProfileSnapshot profile) =>
        new(GetProfileStatus.Found, profile);

    public static GetProfileResult NotSignedIn() =>
        new(GetProfileStatus.NotSignedIn, null);

    public static GetProfileResult NotFound() =>
        new(GetProfileStatus.NotFound, null);
}
