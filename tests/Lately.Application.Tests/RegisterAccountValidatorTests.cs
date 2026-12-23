using Lately.Application.Accounts;
using Lately.Domain.Profiles;

namespace Lately.Application.Tests;

public class RegisterAccountValidatorTests
{
    [Fact]
    public void Validate_accepts_a_complete_command()
    {
        var errors = RegisterAccountValidator.Validate(
            new RegisterAccountCommand("ada@example.com", "ValidPass1", "Ada Lovelace", "ada_l"));

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_rejects_invalid_email(string? email)
    {
        var errors = RegisterAccountValidator.Validate(
            new RegisterAccountCommand(email, "ValidPass1", "Ada", "ada"));

        Assert.True(errors.ContainsKey("email"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("short1A")]
    [InlineData("alllowercase1")]
    [InlineData("ALLUPPERCASE1")]
    [InlineData("NoDigitsHere")]
    public void Validate_rejects_invalid_password(string? password)
    {
        var errors = RegisterAccountValidator.Validate(
            new RegisterAccountCommand("ada@example.com", password, "Ada", "ada"));

        Assert.True(errors.ContainsKey("password"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("ada-l")]
    [InlineData("ada l")]
    public void Validate_rejects_invalid_handle(string handle)
    {
        var errors = RegisterAccountValidator.Validate(
            new RegisterAccountCommand("ada@example.com", "ValidPass1", "Ada", handle));

        Assert.True(errors.ContainsKey("handle"));
    }

    [Fact]
    public void Validate_rejects_a_long_display_name()
    {
        var errors = RegisterAccountValidator.Validate(
            new RegisterAccountCommand(
                "ada@example.com",
                "ValidPass1",
                new string('a', Profile.MaxDisplayNameLength + 1),
                "ada"));

        Assert.True(errors.ContainsKey("displayName"));
    }
}
