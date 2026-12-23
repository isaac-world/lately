using Lately.Domain.Profiles;
using Lately.Domain.Users;

namespace Lately.Application.Accounts;

public static class RegisterAccountValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(RegisterAccountCommand command)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        ValidateEmail(command.Email, errors);
        ValidatePassword(command.Password, errors);
        ValidateDisplayName(command.DisplayName, errors);
        ValidateHandle(command.Handle, errors);

        return errors;
    }

    private static void ValidateEmail(string? email, IDictionary<string, string[]> errors)
    {
        try
        {
            _ = User.NormalizeEmail(email ?? string.Empty);
        }
        catch (ArgumentException)
        {
            errors["email"] = ["Enter a valid email."];
        }
    }

    private static void ValidatePassword(string? password, IDictionary<string, string[]> errors)
    {
        if (string.IsNullOrEmpty(password) || !PasswordRules.IsSatisfied(password))
        {
            errors["password"] = [PasswordRules.Requirements];
        }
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
}
