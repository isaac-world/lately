using Lately.Domain.Profiles;
using Lately.Domain.Users;

namespace Lately.Domain.Tests;

public class UserTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_normalizes_email_and_sets_identity_names()
    {
        var user = User.Create("  Ada@Example.COM ", CreatedAt);

        Assert.Equal("ada@example.com", user.Email);
        Assert.Equal("ADA@EXAMPLE.COM", user.NormalizedEmail);
        Assert.Equal("ada@example.com", user.UserName);
        Assert.Equal("ADA@EXAMPLE.COM", user.NormalizedUserName);
        Assert.Equal(CreatedAt, user.CreatedAt);
        Assert.False(string.IsNullOrWhiteSpace(user.SecurityStamp));
        Assert.Null(user.PasswordHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("@example.com")]
    [InlineData("ada@")]
    [InlineData("ada@@example.com")]
    public void Create_rejects_invalid_email(string email)
    {
        Assert.Throws<ArgumentException>(() => User.Create(email, CreatedAt));
    }

    [Fact]
    public void AttachProfile_requires_matching_user_id()
    {
        var user = User.Create("ada@example.com", CreatedAt);
        var other = User.Create("grace@example.com", CreatedAt);
        var profile = Profile.Create(other.Id, "Grace", "grace", CreatedAt);

        Assert.Throws<InvalidOperationException>(() => user.AttachProfile(profile));
    }

    [Fact]
    public void AttachProfile_rejects_a_second_profile()
    {
        var user = User.Create("ada@example.com", CreatedAt);
        var first = Profile.Create(user.Id, "Ada", "ada", CreatedAt);
        var second = Profile.Create(user.Id, "Ada Lovelace", "ada_l", CreatedAt);

        user.AttachProfile(first);

        Assert.Throws<InvalidOperationException>(() => user.AttachProfile(second));
        Assert.Same(first, user.Profile);
    }
}
