using Lately.Domain.Follows;

namespace Lately.Domain.Tests;

public class FollowTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_stores_follower_followed_user_and_created_at()
    {
        var followerUserId = Guid.NewGuid();
        var followedUserId = Guid.NewGuid();

        var follow = Follow.Create(followerUserId, followedUserId, CreatedAt);

        Assert.Equal(followerUserId, follow.FollowerUserId);
        Assert.Equal(followedUserId, follow.FollowedUserId);
        Assert.Equal(CreatedAt, follow.CreatedAt);
    }

    [Fact]
    public void Create_rejects_empty_follower_user_id()
    {
        Assert.Throws<ArgumentException>(
            () => Follow.Create(Guid.Empty, Guid.NewGuid(), CreatedAt));
    }

    [Fact]
    public void Create_rejects_empty_followed_user_id()
    {
        Assert.Throws<ArgumentException>(
            () => Follow.Create(Guid.NewGuid(), Guid.Empty, CreatedAt));
    }

    [Fact]
    public void Create_rejects_self_follow()
    {
        var userId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(
            () => Follow.Create(userId, userId, CreatedAt));
    }
}
