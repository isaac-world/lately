using System.Text.RegularExpressions;

namespace Lately.Domain.Profiles;

/// <summary>
/// A user's follower-visible page. Profiles are not public to the whole world by default.
/// </summary>
public partial class Profile
{
    public const int MaxDisplayNameLength = 80;
    public const int MinHandleLength = 3;
    public const int MaxHandleLength = 32;
    public const int MaxBioLength = 280;

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string DisplayName { get; private set; } = null!;

    public string Handle { get; private set; } = null!;

    public string? Bio { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public Users.User User { get; private set; } = null!;

    private Profile()
    {
    }

    public static Profile Create(
        Guid userId,
        string displayName,
        string handle,
        DateTimeOffset createdAt,
        string? bio = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        var profile = new Profile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = createdAt,
            UpdatedAt = createdAt,
        };

        profile.SetDisplayName(displayName);
        profile.SetHandle(handle);
        profile.SetBio(bio);

        return profile;
    }

    public void Update(string displayName, string handle, string? bio, DateTimeOffset updatedAt)
    {
        SetDisplayName(displayName);
        SetHandle(handle);
        SetBio(bio);
        UpdatedAt = updatedAt;
    }

    private void SetDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name is required.", nameof(displayName));
        }

        var trimmed = displayName.Trim();

        if (trimmed.Length > MaxDisplayNameLength)
        {
            throw new ArgumentException(
                $"Display name must be at most {MaxDisplayNameLength} characters.",
                nameof(displayName));
        }

        DisplayName = trimmed;
    }

    private void SetHandle(string handle)
    {
        if (string.IsNullOrWhiteSpace(handle))
        {
            throw new ArgumentException("Handle is required.", nameof(handle));
        }

        var normalized = handle.Trim().ToLowerInvariant();

        if (normalized.Length is < MinHandleLength or > MaxHandleLength
            || !HandlePattern().IsMatch(normalized))
        {
            throw new ArgumentException(
                $"Handle must be {MinHandleLength} to {MaxHandleLength} characters: lowercase letters, digits, or underscore.",
                nameof(handle));
        }

        Handle = normalized;
    }

    private void SetBio(string? bio)
    {
        if (string.IsNullOrWhiteSpace(bio))
        {
            Bio = null;
            return;
        }

        var trimmed = bio.Trim();

        if (trimmed.Length > MaxBioLength)
        {
            throw new ArgumentException(
                $"Bio must be at most {MaxBioLength} characters.",
                nameof(bio));
        }

        Bio = trimmed;
    }

    [GeneratedRegex("^[a-z0-9_]+$")]
    private static partial Regex HandlePattern();
}
