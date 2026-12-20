using Lately.Domain.Profiles;

namespace Lately.Domain.Tests;

public class ProfileTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_trims_and_normalizes_handle()
    {
        var userId = Guid.NewGuid();

        var profile = Profile.Create(userId, "  Ada Lovelace  ", " Ada_L ", CreatedAt, "  Notes  ");

        Assert.Equal(userId, profile.UserId);
        Assert.Equal("Ada Lovelace", profile.DisplayName);
        Assert.Equal("ada_l", profile.Handle);
        Assert.Equal("Notes", profile.Bio);
        Assert.Equal(CreatedAt, profile.CreatedAt);
        Assert.Equal(CreatedAt, profile.UpdatedAt);
    }

    [Fact]
    public void Create_treats_blank_bio_as_missing()
    {
        var profile = Profile.Create(Guid.NewGuid(), "Ada", "ada", CreatedAt, "   ");

        Assert.Null(profile.Bio);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("ada-l")]
    [InlineData("ada l")]
    public void Create_rejects_invalid_handle(string handle)
    {
        Assert.Throws<ArgumentException>(
            () => Profile.Create(Guid.NewGuid(), "Ada", handle, CreatedAt));
    }

    [Fact]
    public void Create_rejects_empty_user_id()
    {
        Assert.Throws<ArgumentException>(
            () => Profile.Create(Guid.Empty, "Ada", "ada", CreatedAt));
    }

    [Fact]
    public void Update_changes_editable_fields()
    {
        var profile = Profile.Create(Guid.NewGuid(), "Ada", "ada", CreatedAt, "Old");
        var updatedAt = CreatedAt.AddDays(1);

        profile.Update("Ada L.", "ada_l", "New", updatedAt);

        Assert.Equal("Ada L.", profile.DisplayName);
        Assert.Equal("ada_l", profile.Handle);
        Assert.Equal("New", profile.Bio);
        Assert.Equal(updatedAt, profile.UpdatedAt);
        Assert.Equal(CreatedAt, profile.CreatedAt);
    }
}
