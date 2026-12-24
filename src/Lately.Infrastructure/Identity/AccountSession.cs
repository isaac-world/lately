using Lately.Application.Accounts;
using Lately.Domain.Users;
using Lately.Infrastructure.Persistence;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lately.Infrastructure.Identity;

public sealed class AccountSession : IAccountSession
{
    private static readonly User DummyUser = User.Create("nobody@example.com", DateTimeOffset.UnixEpoch);

    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly LatelyDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AccountSession(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        LatelyDbContext dbContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Lately.Application.Accounts.SignInResult> SignInAsync(
        SignInCommand command,
        CancellationToken cancellationToken)
    {
        var errors = SignInValidator.Validate(command);
        if (errors.Count > 0)
        {
            return Lately.Application.Accounts.SignInResult.Invalid(errors);
        }

        var email = User.NormalizeEmail(command.Email!);
        var password = command.Password!;
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            // Keep similar work to a real check so a missing account is harder to time.
            _ = _userManager.PasswordHasher.HashPassword(DummyUser, password);
            return Lately.Application.Accounts.SignInResult.InvalidCredentials();
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true);

        if (!passwordResult.Succeeded)
        {
            return Lately.Application.Accounts.SignInResult.InvalidCredentials();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);

        var session = await LoadSessionAsync(user.Id, cancellationToken);
        if (session is null)
        {
            await _signInManager.SignOutAsync();
            return Lately.Application.Accounts.SignInResult.InvalidCredentials();
        }

        return Lately.Application.Accounts.SignInResult.Succeeded(session);
    }

    public Task SignOutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _signInManager.SignOutAsync();
    }

    public async Task<SessionSnapshot?> GetCurrentAsync(CancellationToken cancellationToken)
    {
        var userId = await GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return null;
        }

        return await LoadSessionAsync(userId.Value, cancellationToken);
    }

    public async Task<Guid?> GetCurrentUserIdAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var principal = _httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var user = await _userManager.GetUserAsync(principal);
        return user?.Id;
    }

    private async Task<SessionSnapshot?> LoadSessionAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var profile = await _dbContext.Profiles
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);

        if (profile is null)
        {
            return null;
        }

        return new SessionSnapshot(userId, profile.DisplayName, profile.Handle);
    }
}
