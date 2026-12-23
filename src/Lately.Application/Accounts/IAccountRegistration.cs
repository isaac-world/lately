namespace Lately.Application.Accounts;

public interface IAccountRegistration
{
    Task<RegisterAccountResult> RegisterAsync(
        RegisterAccountCommand command,
        CancellationToken cancellationToken);
}
