using Lately.Domain.Users;

namespace Lately.Application.Accounts;

public static class SignInValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(SignInCommand command)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        try
        {
            _ = User.NormalizeEmail(command.Email ?? string.Empty);
        }
        catch (ArgumentException)
        {
            errors["email"] = ["Enter a valid email."];
        }

        if (string.IsNullOrEmpty(command.Password))
        {
            errors["password"] = ["Enter a password."];
        }

        return errors;
    }
}
