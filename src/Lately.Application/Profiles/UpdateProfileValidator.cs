using Lately.Domain.Profiles;

namespace Lately.Application.Profiles;

public static class UpdateProfileValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(UpdateProfileCommand command)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        ValidateDisplayName(command.DisplayName, errors);
        ValidateHandle(command.Handle, errors);
        ValidateBio(command.Bio, errors);

        return errors;
    }

    private static void ValidateDisplayName(string? displayName, IDictionary<string, string[]> errors)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            errors["displayName"] = ["Enter a display name."];
            return;
        }

        if (displayName.Trim().Length > Profile.MaxDisplayNameLength)
        {
            errors["displayName"] =
            [
                $"Display name must be at most {Profile.MaxDisplayNameLength} characters.",
            ];
        }
    }

    private static void ValidateHandle(string? handle, IDictionary<string, string[]> errors)
    {
        try
        {
            _ = Profile.Create(Guid.NewGuid(), "Member", handle ?? string.Empty, DateTimeOffset.UtcNow);
        }
        catch (ArgumentException)
        {
            errors["handle"] =
            [
                $"Handle must be {Profile.MinHandleLength} to {Profile.MaxHandleLength} characters: lowercase letters, digits, or underscore.",
            ];
        }
    }

    private static void ValidateBio(string? bio, IDictionary<string, string[]> errors)
    {
        if (string.IsNullOrWhiteSpace(bio))
        {
            return;
        }

        if (bio.Trim().Length > Profile.MaxBioLength)
        {
            errors["bio"] =
            [
                $"Bio must be at most {Profile.MaxBioLength} characters.",
            ];
        }
    }
}
