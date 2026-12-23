namespace Lately.Application.Accounts;

public sealed record SignInCommand(string? Email, string? Password);
