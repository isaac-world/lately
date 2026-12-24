namespace Lately.Application.Follows;

public interface IFollowService
{
    Task<FollowResult> FollowAsync(string handle, CancellationToken cancellationToken);

    Task<UnfollowResult> UnfollowAsync(string handle, CancellationToken cancellationToken);

    Task<ListFollowingResult> ListFollowingAsync(CancellationToken cancellationToken);

    Task<GetVisibleProfileResult> GetVisibleProfileAsync(
        string handle,
        CancellationToken cancellationToken);
}
