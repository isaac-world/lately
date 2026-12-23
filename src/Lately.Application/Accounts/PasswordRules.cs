namespace Lately.Application.Accounts;

/// <summary>
/// Password rules for email registration. ASP.NET Core Identity enforces the same values.
/// </summary>
public static class PasswordRules
{
    public const int MinLength = 8;

    public const string Requirements =
        "Password must be at least 8 characters and include an uppercase letter, a lowercase letter, and a digit.";

    public static bool IsSatisfied(string password)
    {
        if (password.Length < MinLength)
        {
            return false;
        }

        var hasUpper = false;
        var hasLower = false;
        var hasDigit = false;

        foreach (var character in password)
        {
            if (char.IsUpper(character))
            {
                hasUpper = true;
            }
            else if (char.IsLower(character))
            {
                hasLower = true;
            }
            else if (char.IsDigit(character))
            {
                hasDigit = true;
            }
        }

        return hasUpper && hasLower && hasDigit;
    }
}
