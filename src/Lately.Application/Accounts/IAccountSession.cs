namespace Lately.Application.Accounts;

public interface IAccountSession
{
    Task<SignInResult> SignInAsync(
        SignInCommand command,
        CancellationToken cancellationToken);

    Task SignOutAsync(CancellationToken cancellationToken);

    Task<SessionSnapshot?> GetCurrentAsync(CancellationToken cancellationToken);

    Task<Guid?> GetCurrentUserIdAsync(CancellationToken cancellationToken);
}
