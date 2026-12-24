using Lately.Application.Accounts;
using Lately.Application.Follows;
using Lately.Application.Profiles;
using Lately.Domain.Follows;
using Lately.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace Lately.Infrastructure.Follows;

public sealed class FollowService : IFollowService
{
    private readonly IAccountSession _session;
    private readonly LatelyDbContext _dbContext;

    public FollowService(IAccountSession session, LatelyDbContext dbContext)
    {
        _session = session;
        _dbContext = dbContext;
    }

    public async Task<FollowResult> FollowAsync(string handle, CancellationToken cancellationToken)
    {
        var userId = await _session.GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return FollowResult.NotSignedIn();
        }

        var target = await FindProfileByHandleAsync(handle, cancellationToken);
        if (target is null)
        {
            return FollowResult.UnknownHandle();
        }

        if (target.UserId == userId.Value)
        {
            return FollowResult.SelfFollow();
        }

        var alreadyFollowing = await _dbContext.Follows.AnyAsync(
            follow => follow.FollowerUserId == userId.Value && follow.FollowedUserId == target.UserId,
            cancellationToken);
        if (alreadyFollowing)
        {
            return FollowResult.Followed();
        }

        var follow = Follow.Create(userId.Value, target.UserId, DateTimeOffset.UtcNow);
        _dbContext.Follows.Add(follow);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return FollowResult.Followed();
        }

        return FollowResult.Followed();
    }

    public async Task<UnfollowResult> UnfollowAsync(string handle, CancellationToken cancellationToken)
    {
        var userId = await _session.GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return UnfollowResult.NotSignedIn();
        }

        var target = await FindProfileByHandleAsync(handle, cancellationToken);
        if (target is null)
        {
            return UnfollowResult.UnknownHandle();
        }

        var existing = await _dbContext.Follows.SingleOrDefaultAsync(
            follow => follow.FollowerUserId == userId.Value && follow.FollowedUserId == target.UserId,
            cancellationToken);
        if (existing is null)
        {
            return UnfollowResult.Unfollowed();
        }

        _dbContext.Follows.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return UnfollowResult.Unfollowed();
    }

    public async Task<ListFollowingResult> ListFollowingAsync(CancellationToken cancellationToken)
    {
        var userId = await _session.GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return ListFollowingResult.NotSignedIn();
        }

        var following = await (
            from follow in _dbContext.Follows.AsNoTracking()
            join profile in _dbContext.Profiles.AsNoTracking()
                on follow.FollowedUserId equals profile.UserId
            where follow.FollowerUserId == userId.Value
            orderby profile.Handle
            select new FollowingSnapshot(profile.Handle, profile.DisplayName))
            .ToListAsync(cancellationToken);

        return ListFollowingResult.Found(following);
    }

    public async Task<GetVisibleProfileResult> GetVisibleProfileAsync(
        string handle,
        CancellationToken cancellationToken)
    {
        var userId = await _session.GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return GetVisibleProfileResult.NotSignedIn();
        }

        var profile = await FindProfileByHandleAsync(handle, cancellationToken);
        if (profile is null)
        {
            return GetVisibleProfileResult.NotFound();
        }

        if (profile.UserId == userId.Value)
        {
            return GetVisibleProfileResult.Found(ToSnapshot(profile));
        }

        var follows = await _dbContext.Follows.AnyAsync(
            follow => follow.FollowerUserId == userId.Value && follow.FollowedUserId == profile.UserId,
            cancellationToken);
        if (!follows)
        {
            return GetVisibleProfileResult.Forbidden();
        }

        return GetVisibleProfileResult.Found(ToSnapshot(profile));
    }

    private async Task<Domain.Profiles.Profile?> FindProfileByHandleAsync(
        string handle,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(handle))
        {
            return null;
        }

        var normalized = handle.Trim().ToLowerInvariant();
        return await _dbContext.Profiles
            .AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.Handle == normalized, cancellationToken);
    }

    private static ProfileSnapshot ToSnapshot(Domain.Profiles.Profile profile) =>
        new(profile.DisplayName, profile.Handle, profile.Bio, profile.CreatedAt, profile.UpdatedAt);

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException postgres
        && postgres.SqlState == PostgresErrorCodes.UniqueViolation;
}
