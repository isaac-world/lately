namespace Lately.Domain.Follows;

/// <summary>
/// A follow lets one user see another user's profile. Follows are instant; there is no approval queue.
/// </summary>
public class Follow
{
    public Guid FollowerUserId { get; private set; }

    public Guid FollowedUserId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Follow()
    {
    }

    public static Follow Create(
        Guid followerUserId,
        Guid followedUserId,
        DateTimeOffset createdAt)
    {
        if (followerUserId == Guid.Empty)
        {
            throw new ArgumentException("Follower user id is required.", nameof(followerUserId));
        }

        if (followedUserId == Guid.Empty)
        {
            throw new ArgumentException("Followed user id is required.", nameof(followedUserId));
        }

        if (followerUserId == followedUserId)
        {
            throw new ArgumentException("A user cannot follow themselves.", nameof(followedUserId));
        }

        return new Follow
        {
            FollowerUserId = followerUserId,
            FollowedUserId = followedUserId,
            CreatedAt = createdAt,
        };
    }
}
