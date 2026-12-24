namespace Lately.Application.Profiles;

public enum UpdateProfileStatus
{
    Saved,
    Invalid,
    HandleTaken,
    NotSignedIn,
}

public sealed record UpdateProfileResult(
    UpdateProfileStatus Status,
    ProfileSnapshot? Profile,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public static UpdateProfileResult Saved(ProfileSnapshot profile) =>
        new(UpdateProfileStatus.Saved, profile, EmptyErrors);

    public static UpdateProfileResult Invalid(IReadOnlyDictionary<string, string[]> errors) =>
        new(UpdateProfileStatus.Invalid, null, errors);

    public static UpdateProfileResult HandleTaken() =>
        new(UpdateProfileStatus.HandleTaken, null, EmptyErrors);

    public static UpdateProfileResult NotSignedIn() =>
        new(UpdateProfileStatus.NotSignedIn, null, EmptyErrors);

    private static readonly IReadOnlyDictionary<string, string[]> EmptyErrors =
        new Dictionary<string, string[]>();
}
