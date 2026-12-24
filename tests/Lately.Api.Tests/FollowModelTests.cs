using Lately.Domain.Follows;
using Lately.Domain.Profiles;
using Lately.Domain.Users;
using Lately.Infrastructure.Persistence;
using Lately.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

using Npgsql;

namespace Lately.Api.Tests;

[Collection(PostgresCollection.Name)]
public class FollowModelTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);

    private readonly PostgresFixture _postgres;

    public FollowModelTests(PostgresFixture postgres)
    {
        _postgres = postgres;
    }

    [Fact]
    public void Model_maps_follows_with_composite_key_index_and_cascade()
    {
        using var context = _postgres.CreateContext();
        var follow = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(Follow));

        Assert.NotNull(follow);
        Assert.Equal("follows", follow.GetTableName());

        var key = follow.FindPrimaryKey();
        Assert.NotNull(key);
        Assert.Equal(
            [nameof(Follow.FollowerUserId), nameof(Follow.FollowedUserId)],
            key.Properties.Select(property => property.Name));

        Assert.Contains(
            follow.GetIndexes(),
            index => index.GetDatabaseName() == "ix_follows_followed_user_id"
                && index.Properties.Any(property => property.Name == nameof(Follow.FollowedUserId)));

        var check = Assert.Single(follow.GetCheckConstraints());
        Assert.Equal(FollowConfiguration.NoSelfFollowConstraintName, check.Name);

        var foreignKeys = follow.GetForeignKeys().ToList();
        Assert.Equal(2, foreignKeys.Count);
        Assert.All(foreignKeys, foreignKey =>
        {
            Assert.Equal(typeof(User), foreignKey.PrincipalEntityType.ClrType);
            Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
        });
    }

    [Fact]
    public async Task Stores_a_follow()
    {
        await using var context = _postgres.CreateContext();
        var follower = CreateUserWithProfile("follower");
        var followed = CreateUserWithProfile("followed");
        context.Users.AddRange(follower, followed);
        await context.SaveChangesAsync();

        context.Follows.Add(Follow.Create(follower.Id, followed.Id, CreatedAt));
        await context.SaveChangesAsync();

        await using var read = _postgres.CreateContext();
        var stored = await read.Follows.SingleAsync(
            candidate => candidate.FollowerUserId == follower.Id
                && candidate.FollowedUserId == followed.Id);

        Assert.Equal(CreatedAt, stored.CreatedAt);
    }

    [Fact]
    public async Task Rejects_a_self_follow_at_the_database()
    {
        await using var context = _postgres.CreateContext();
        var user = CreateUserWithProfile("self");
        context.Users.Add(user);
        await context.SaveChangesAsync();

        await using var connection = new NpgsqlConnection(TestConnectionString());
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO follows ("FollowerUserId", "FollowedUserId", "CreatedAt")
            VALUES (@userId, @userId, @createdAt)
            """;
        command.Parameters.AddWithValue("userId", user.Id);
        command.Parameters.AddWithValue("createdAt", CreatedAt);

        var exception = await Assert.ThrowsAsync<PostgresException>(
            () => command.ExecuteNonQueryAsync());
        Assert.Equal(PostgresErrorCodes.CheckViolation, exception.SqlState);
    }

    [Fact]
    public async Task Deleting_a_user_deletes_their_follows()
    {
        await using var context = _postgres.CreateContext();
        var follower = CreateUserWithProfile("gone");
        var followed = CreateUserWithProfile("kept");
        context.Users.AddRange(follower, followed);
        context.Follows.Add(Follow.Create(follower.Id, followed.Id, CreatedAt));
        await context.SaveChangesAsync();

        context.Users.Remove(follower);
        await context.SaveChangesAsync();

        await using var read = _postgres.CreateContext();
        Assert.False(await read.Follows.AnyAsync(
            candidate => candidate.FollowerUserId == follower.Id
                || candidate.FollowedUserId == follower.Id));
        Assert.True(await read.Users.AnyAsync(candidate => candidate.Id == followed.Id));
    }

    [Fact]
    public async Task AddFollows_migration_is_reversible()
    {
        await using var context = CreateMigrationContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
        Assert.True(await TableExistsAsync(context, "follows"));

        var migrator = context.GetInfrastructure().GetRequiredService<IMigrator>();
        await migrator.MigrateAsync("AddUserAndProfile");
        Assert.False(await TableExistsAsync(context, "follows"));
        Assert.True(await TableExistsAsync(context, "users"));
        Assert.True(await TableExistsAsync(context, "profiles"));

        await migrator.MigrateAsync();
        Assert.True(await TableExistsAsync(context, "follows"));
    }

    private LatelyDbContext CreateMigrationContext()
    {
        var builder = new NpgsqlConnectionStringBuilder(_postgres.ConnectionString)
        {
            Database = "lately_migrate_test",
        };

        var options = new DbContextOptionsBuilder<LatelyDbContext>()
            .UseNpgsql(builder.ConnectionString)
            .Options;

        return new LatelyDbContext(options);
    }

    private string TestConnectionString()
    {
        var builder = new NpgsqlConnectionStringBuilder(_postgres.ConnectionString)
        {
            Database = PostgresFixture.DatabaseName,
        };
        return builder.ConnectionString;
    }

    private static User CreateUserWithProfile(string prefix)
    {
        var user = User.Create($"{prefix}-{Guid.NewGuid():N}@example.com", CreatedAt);
        var handle = UniqueHandle(prefix);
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
