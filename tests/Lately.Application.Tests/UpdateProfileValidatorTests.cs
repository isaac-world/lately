using Lately.Application.Profiles;
using Lately.Domain.Profiles;

namespace Lately.Application.Tests;

public class UpdateProfileValidatorTests
{
    [Fact]
    public void Validate_accepts_a_complete_command()
    {
        var errors = UpdateProfileValidator.Validate(
            new UpdateProfileCommand("Ada Lovelace", "ada_l", "Notes"));

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_accepts_a_blank_bio()
    {
        var errors = UpdateProfileValidator.Validate(
            new UpdateProfileCommand("Ada Lovelace", "ada_l", "   "));

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_rejects_a_missing_display_name(string? displayName)
    {
        var errors = UpdateProfileValidator.Validate(
            new UpdateProfileCommand(displayName, "ada", null));

        Assert.True(errors.ContainsKey("displayName"));
    }

    [Fact]
    public void Validate_rejects_a_long_display_name()
    {
        var errors = UpdateProfileValidator.Validate(
            new UpdateProfileCommand(
                new string('a', Profile.MaxDisplayNameLength + 1),
                "ada",
                null));

        Assert.True(errors.ContainsKey("displayName"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("ada-l")]
    [InlineData("ada l")]
    public void Validate_rejects_invalid_handle(string handle)
    {
        var errors = UpdateProfileValidator.Validate(
            new UpdateProfileCommand("Ada", handle, null));

        Assert.True(errors.ContainsKey("handle"));
    }

    [Fact]
    public void Validate_rejects_a_long_bio()
    {
        var errors = UpdateProfileValidator.Validate(
            new UpdateProfileCommand(
                "Ada",
                "ada",
                new string('a', Profile.MaxBioLength + 1)));

        Assert.True(errors.ContainsKey("bio"));
    }
}
