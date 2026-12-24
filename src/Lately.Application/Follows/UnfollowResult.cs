namespace Lately.Application.Follows;

public enum UnfollowStatus
{
    Unfollowed,
    NotSignedIn,
    UnknownHandle,
}

public sealed record UnfollowResult(UnfollowStatus Status)
{
    public static UnfollowResult Unfollowed() => new(UnfollowStatus.Unfollowed);

    public static UnfollowResult NotSignedIn() => new(UnfollowStatus.NotSignedIn);

    public static UnfollowResult UnknownHandle() => new(UnfollowStatus.UnknownHandle);
}
