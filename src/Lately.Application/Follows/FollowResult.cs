namespace Lately.Application.Follows;

public enum FollowStatus
{
    Followed,
    NotSignedIn,
    UnknownHandle,
    SelfFollow,
}

public sealed record FollowResult(FollowStatus Status)
{
    public static FollowResult Followed() => new(FollowStatus.Followed);

    public static FollowResult NotSignedIn() => new(FollowStatus.NotSignedIn);

    public static FollowResult UnknownHandle() => new(FollowStatus.UnknownHandle);

    public static FollowResult SelfFollow() => new(FollowStatus.SelfFollow);
}
