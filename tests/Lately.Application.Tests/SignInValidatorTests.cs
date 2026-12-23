using Lately.Application.Accounts;

namespace Lately.Application.Tests;

public class SignInValidatorTests
{
    [Fact]
    public void Validate_accepts_email_and_password()
    {
        var errors = SignInValidator.Validate(new SignInCommand("ada@example.com", "anything"));

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_rejects_invalid_email(string? email)
    {
        var errors = SignInValidator.Validate(new SignInCommand(email, "ValidPass1"));

        Assert.True(errors.ContainsKey("email"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_rejects_a_missing_password(string? password)
    {
        var errors = SignInValidator.Validate(new SignInCommand("ada@example.com", password));

        Assert.True(errors.ContainsKey("password"));
    }
}
