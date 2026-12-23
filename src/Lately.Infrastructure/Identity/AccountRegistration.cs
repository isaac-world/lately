using Lately.Application.Accounts;
using Lately.Domain.Profiles;
using Lately.Domain.Users;
using Lately.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace Lately.Infrastructure.Identity;

public sealed class AccountRegistration : IAccountRegistration
{
    private readonly UserManager<User> _userManager;
    private readonly LatelyDbContext _dbContext;

    public AccountRegistration(UserManager<User> userManager, LatelyDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<RegisterAccountResult> RegisterAsync(
        RegisterAccountCommand command,
        CancellationToken cancellationToken)
    {
        var errors = RegisterAccountValidator.Validate(command);
        if (errors.Count > 0)
        {
            return RegisterAccountResult.Invalid(errors);
        }

        var email = User.NormalizeEmail(command.Email!);
        var password = command.Password!;
        var displayName = command.DisplayName!;
        var handle = command.Handle!;

        var passwordErrors = await ValidatePasswordWithIdentityAsync(password);
        if (passwordErrors.Count > 0)
        {
            return RegisterAccountResult.Invalid(
                new Dictionary<string, string[]> { ["password"] = [.. passwordErrors] });
        }

        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            // Keep the same work as a create so a duplicate email is harder to time.
            _ = _userManager.PasswordHasher.HashPassword(existingUser, password);
            return RegisterAccountResult.Accepted();
        }

        var normalizedHandle = handle.Trim().ToLowerInvariant();
        var handleTaken = await _dbContext.Profiles
            .AnyAsync(profile => profile.Handle == normalizedHandle, cancellationToken);
        if (handleTaken)
        {
            return RegisterAccountResult.HandleTaken();
        }

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var createdAt = DateTimeOffset.UtcNow;
            var user = User.Create(email, createdAt);
            var createResult = await _userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return await MapCreateFailureAsync(createResult, email, cancellationToken);
            }

            var profile = Profile.Create(user.Id, displayName, handle, createdAt);
            user.AttachProfile(profile);
            _dbContext.Profiles.Add(profile);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return RegisterAccountResult.Accepted();
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            await transaction.RollbackAsync(cancellationToken);
            return await MapUniqueViolationAsync(email, normalizedHandle, cancellationToken);
        }
    }

    private async Task<IReadOnlyList<string>> ValidatePasswordWithIdentityAsync(string password)
    {
        var probe = User.Create("probe@example.com", DateTimeOffset.UtcNow);
        var failures = new List<string>();

        foreach (var validator in _userManager.PasswordValidators)
        {
            var result = await validator.ValidateAsync(_userManager, probe, password);
            if (!result.Succeeded)
            {
                failures.AddRange(result.Errors.Select(error => error.Description));
            }
        }

        return failures;
    }

    private async Task<RegisterAccountResult> MapCreateFailureAsync(
        IdentityResult createResult,
        string email,
        CancellationToken cancellationToken)
    {
        if (createResult.Errors.Any(error =>
                error.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            return RegisterAccountResult.Accepted();
        }

        var passwordErrors = createResult.Errors
            .Where(error => error.Code.StartsWith("Password", StringComparison.Ordinal))
            .Select(error => error.Description)
            .ToArray();

        if (passwordErrors.Length > 0)
        {
            return RegisterAccountResult.Invalid(
                new Dictionary<string, string[]> { ["password"] = passwordErrors });
        }

        var racedUser = await _userManager.FindByEmailAsync(email);
        if (racedUser is not null)
        {
            return RegisterAccountResult.Accepted();
        }

        cancellationToken.ThrowIfCancellationRequested();
        return RegisterAccountResult.Invalid(
            new Dictionary<string, string[]>
            {
                ["email"] = ["Could not create an account. Check the form and try again."],
            });
    }

    private async Task<RegisterAccountResult> MapUniqueViolationAsync(
        string email,
        string handle,
        CancellationToken cancellationToken)
    {
        var racedUser = await _userManager.FindByEmailAsync(email);
        if (racedUser is not null)
        {
            return RegisterAccountResult.Accepted();
        }

        var handleTaken = await _dbContext.Profiles
            .AnyAsync(profile => profile.Handle == handle, cancellationToken);
        if (handleTaken)
        {
            return RegisterAccountResult.HandleTaken();
        }

        return RegisterAccountResult.Accepted();
    }

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException postgres
        && postgres.SqlState == PostgresErrorCodes.UniqueViolation;
}
