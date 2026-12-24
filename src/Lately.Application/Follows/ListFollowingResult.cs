namespace Lately.Application.Follows;

public enum ListFollowingStatus
{
    Found,
    NotSignedIn,
}

public sealed record ListFollowingResult(
    ListFollowingStatus Status,
    IReadOnlyList<FollowingSnapshot> Following)
{
    public static ListFollowingResult Found(IReadOnlyList<FollowingSnapshot> following) =>
        new(ListFollowingStatus.Found, following);

    public static ListFollowingResult NotSignedIn() =>
        new(ListFollowingStatus.NotSignedIn, []);
}
