using Lately.Application.Accounts;
using Lately.Application.Profiles;
using Lately.Domain.Profiles;
using Lately.Domain.Users;
using Lately.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace Lately.Infrastructure.Profiles;

public sealed class ProfileService : IProfileService
{
    private readonly IAccountSession _session;
    private readonly UserManager<User> _userManager;
    private readonly LatelyDbContext _dbContext;

    public ProfileService(
        IAccountSession session,
        UserManager<User> userManager,
        LatelyDbContext dbContext)
    {
        _session = session;
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<GetProfileResult> GetCurrentAsync(CancellationToken cancellationToken)
    {
        var userId = await _session.GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return GetProfileResult.NotSignedIn();
        }

        var profile = await _dbContext.Profiles
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.UserId == userId.Value, cancellationToken);

        if (profile is null)
        {
            return GetProfileResult.NotFound();
        }

        return GetProfileResult.Found(ToSnapshot(profile));
    }

    public async Task<UpdateProfileResult> UpdateCurrentAsync(
        UpdateProfileCommand command,
        CancellationToken cancellationToken)
    {
        var userId = await _session.GetCurrentUserIdAsync(cancellationToken);
        if (userId is null)
        {
            return UpdateProfileResult.NotSignedIn();
        }

        var errors = UpdateProfileValidator.Validate(command);
        if (errors.Count > 0)
        {
            return UpdateProfileResult.Invalid(errors);
        }

        var displayName = command.DisplayName!;
        var handle = command.Handle!;
        var bio = command.Bio;
        var normalizedHandle = handle.Trim().ToLowerInvariant();

        var handleTaken = await _dbContext.Profiles.AnyAsync(
            profile => profile.Handle == normalizedHandle && profile.UserId != userId.Value,
            cancellationToken);
        if (handleTaken)
        {
            return UpdateProfileResult.HandleTaken();
        }

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user is null)
        {
            return UpdateProfileResult.NotSignedIn();
        }

        var existing = await _dbContext.Profiles
            .SingleOrDefaultAsync(profile => profile.UserId == userId.Value, cancellationToken);
        var now = DateTimeOffset.UtcNow;

        try
        {
            if (existing is null)
            {
                var created = Profile.Create(user.Id, displayName, handle, now, bio);
                user.AttachProfile(created);
                _dbContext.Profiles.Add(created);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return UpdateProfileResult.Saved(ToSnapshot(created));
            }

            existing.Update(displayName, handle, bio, now);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return UpdateProfileResult.Saved(ToSnapshot(existing));
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return UpdateProfileResult.HandleTaken();
        }
    }

    private static ProfileSnapshot ToSnapshot(Profile profile) =>
        new(profile.DisplayName, profile.Handle, profile.Bio, profile.CreatedAt, profile.UpdatedAt);

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException postgres
        && postgres.SqlState == PostgresErrorCodes.UniqueViolation;
}
