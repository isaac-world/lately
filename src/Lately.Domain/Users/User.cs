using Microsoft.AspNetCore.Identity;

namespace Lately.Domain.Users;

/// <summary>
/// An account. ASP.NET Core Identity stores credentials and external logins on this row.
/// </summary>
public class User : IdentityUser<Guid>
{
    public const int MaxEmailLength = 256;

    public DateTimeOffset CreatedAt { get; private set; }

    public Profiles.Profile? Profile { get; private set; }

    private User()
    {
    }

    public static User Create(string email, DateTimeOffset createdAt)
    {
        var normalizedEmail = NormalizeEmail(email);

        return new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            NormalizedEmail = normalizedEmail.ToUpperInvariant(),
            UserName = normalizedEmail,
            NormalizedUserName = normalizedEmail.ToUpperInvariant(),
            SecurityStamp = Guid.NewGuid().ToString("N"),
            CreatedAt = createdAt,
        };
    }

    public void AttachProfile(Profiles.Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        if (profile.UserId != Id)
        {
            throw new InvalidOperationException("A profile can only be attached to its own user.");
        }

        if (Profile is not null)
        {
            throw new InvalidOperationException("This user already has a profile.");
        }

        Profile = profile;
    }

    public static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        var trimmed = email.Trim();

        if (trimmed.Length > MaxEmailLength)
        {
            throw new ArgumentException(
                $"Email must be at most {MaxEmailLength} characters.",
                nameof(email));
        }

        var at = trimmed.IndexOf('@');
        if (at <= 0 || at != trimmed.LastIndexOf('@') || at == trimmed.Length - 1)
        {
            throw new ArgumentException("Email must be a valid address.", nameof(email));
        }

        return trimmed.ToLowerInvariant();
    }
}
