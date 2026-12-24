using Lately.Domain.Profiles;
using Lately.Domain.Users;
using Lately.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace Lately.Api.Tests;

[Collection(PostgresCollection.Name)]
public class UserProfileModelTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);

    private readonly PostgresFixture _postgres;

    public UserProfileModelTests(PostgresFixture postgres)
    {
        _postgres = postgres;
    }

    [Fact]
    public void Model_maps_user_and_profile_with_unique_constraints()
    {
        using var context = _postgres.CreateContext();
        var model = context.Model;

        var user = model.FindEntityType(typeof(User));
        var profile = model.FindEntityType(typeof(Profile));

        Assert.NotNull(user);
        Assert.NotNull(profile);
        Assert.Equal("users", user.GetTableName());
        Assert.Equal("profiles", profile.GetTableName());

        Assert.Contains(
            user.GetIndexes(),
            index => index.IsUnique && index.Properties.Any(property => property.Name == nameof(User.NormalizedEmail)));
        Assert.Contains(
            profile.GetIndexes(),
            index => index.IsUnique && index.Properties.Any(property => property.Name == nameof(Profile.Handle)));
        Assert.Contains(
            profile.GetIndexes(),
            index => index.IsUnique && index.Properties.Any(property => property.Name == nameof(Profile.UserId)));

        var foreignKey = Assert.Single(profile.GetForeignKeys());
        Assert.Equal(typeof(User), foreignKey.PrincipalEntityType.ClrType);
        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
        Assert.True(foreignKey.IsUnique);
    }

    [Fact]
    public void Model_includes_identity_tables_for_password_and_external_logins()
    {
        using var context = _postgres.CreateContext();
        var tables = context.Model.GetEntityTypes()
            .Select(entity => entity.GetTableName())
            .Where(name => name is not null)
            .ToHashSet();

        Assert.Contains("users", tables);
        Assert.Contains("user_logins", tables);
        Assert.Contains("user_tokens", tables);
        Assert.Contains("user_claims", tables);
        Assert.Contains("roles", tables);
        Assert.Contains("user_roles", tables);
        Assert.Contains("role_claims", tables);
        Assert.Contains("profiles", tables);
        Assert.Contains("follows", tables);
    }

    [Fact]
    public async Task Stores_a_user_with_a_profile()
    {
        await using var context = _postgres.CreateContext();
        var user = User.Create($"ada-{Guid.NewGuid():N}@example.com", CreatedAt);
        var profile = Profile.Create(user.Id, "Ada", $"ada{Guid.NewGuid():N}"[..12], CreatedAt, "Reading");
        user.AttachProfile(profile);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        await using var read = _postgres.CreateContext();
        var stored = await read.Users
            .Include(candidate => candidate.Profile)
            .SingleAsync(candidate => candidate.Id == user.Id);

        Assert.Equal(user.Email, stored.Email);
        Assert.NotNull(stored.Profile);
        Assert.Equal(profile.Handle, stored.Profile.Handle);
        Assert.Equal("Ada", stored.Profile.DisplayName);
        Assert.Equal("Reading", stored.Profile.Bio);
    }

    [Fact]
    public async Task Rejects_a_duplicate_email()
    {
        await using var context = _postgres.CreateContext();
        var email = $"dup-{Guid.NewGuid():N}@example.com";
        var first = CreateUserWithProfile(email, UniqueHandle("one"));
        var second = CreateUserWithProfile(email, UniqueHandle("two"));

        context.Users.Add(first);
        await context.SaveChangesAsync();

        context.Users.Add(second);
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Rejects_a_duplicate_handle()
    {
        await using var context = _postgres.CreateContext();
        var handle = UniqueHandle("same");
        var first = CreateUserWithProfile($"a-{Guid.NewGuid():N}@example.com", handle);
        var second = CreateUserWithProfile($"b-{Guid.NewGuid():N}@example.com", handle);

        context.Users.Add(first);
        await context.SaveChangesAsync();

        context.Users.Add(second);
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Rejects_a_second_profile_for_the_same_user()
    {
        await using var context = _postgres.CreateContext();
        var user = User.Create($"solo-{Guid.NewGuid():N}@example.com", CreatedAt);
        var first = Profile.Create(user.Id, "Ada", UniqueHandle("one"), CreatedAt);
        user.AttachProfile(first);
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var second = Profile.Create(user.Id, "Ada Two", UniqueHandle("two"), CreatedAt);

        await using var write = _postgres.CreateContext();
        write.Profiles.Add(second);
        await Assert.ThrowsAsync<DbUpdateException>(() => write.SaveChangesAsync());
    }

    [Fact]
    public async Task Migration_is_reversible()
    {
        await using var context = CreateMigrationContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
        var migrator = context.GetInfrastructure().GetRequiredService<IMigrator>();

        await migrator.MigrateAsync(Migration.InitialDatabase);
        Assert.False(await TableExistsAsync(context, "users"));
        Assert.False(await TableExistsAsync(context, "profiles"));

        await migrator.MigrateAsync();
        Assert.True(await TableExistsAsync(context, "users"));
        Assert.True(await TableExistsAsync(context, "profiles"));
        Assert.True(await TableExistsAsync(context, "follows"));
    }

    private LatelyDbContext CreateMigrationContext()
    {
        var builder = new Npgsql.NpgsqlConnectionStringBuilder(_postgres.ConnectionString)
        {
            Database = "lately_migrate_test",
        };

        var options = new DbContextOptionsBuilder<LatelyDbContext>()
            .UseNpgsql(builder.ConnectionString)
            .Options;

        return new LatelyDbContext(options);
    }

    private static User CreateUserWithProfile(string email, string handle)
    {
        var user = User.Create(email, CreatedAt);
        var profile = Profile.Create(user.Id, "Member", handle, CreatedAt);
        user.AttachProfile(profile);
        return user;
    }

    private static string UniqueHandle(string prefix)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var handle = $"{prefix}{suffix}";
        return handle.Length <= Profile.MaxHandleLength
            ? handle
            : handle[..Profile.MaxHandleLength];
    }

    private static async Task<bool> TableExistsAsync(LatelyDbContext context, string tableName)
    {
        await using var command = context.Database.GetDbConnection().CreateCommand();
        if (command.Connection!.State != System.Data.ConnectionState.Open)
        {
            await context.Database.OpenConnectionAsync();
        }

        command.CommandText =
            """
            SELECT EXISTS (
                SELECT 1
                FROM information_schema.tables
                WHERE table_schema = 'public' AND table_name = @tableName
            )
            """;
        var parameter = command.CreateParameter();
        parameter.ParameterName = "tableName";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);

        var result = await command.ExecuteScalarAsync();
        return result is true;
    }
}
