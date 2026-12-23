using Lately.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

namespace Lately.Api.Tests;

public sealed class PostgresFixture : IAsyncLifetime
{
    public const string DatabaseName = "lately_test";

    public string ConnectionString { get; } =
        Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
        ?? LatelyDbContextFactory.LocalConnectionString;

    public async Task InitializeAsync()
    {
        var admin = new NpgsqlConnectionStringBuilder(ConnectionString)
        {
            Database = "postgres",
        };

        await using (var connection = new NpgsqlConnection(admin.ConnectionString))
        {
            await connection.OpenAsync();
            await EnsureDatabaseAsync(connection, DatabaseName);
            await EnsureDatabaseAsync(connection, "lately_migrate_test");
        }

        await using var context = CreateContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
    }

    private static async Task EnsureDatabaseAsync(NpgsqlConnection connection, string databaseName)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1 FROM pg_database WHERE datname = @name";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "name";
        parameter.Value = databaseName;
        command.Parameters.Add(parameter);

        var exists = await command.ExecuteScalarAsync();
        if (exists is null)
        {
            command.CommandText = $"CREATE DATABASE {databaseName}";
            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.DuplicateDatabase)
            {
            }
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public LatelyDbContext CreateContext()
    {
        var builder = new NpgsqlConnectionStringBuilder(ConnectionString)
        {
            Database = DatabaseName,
        };

        var options = new DbContextOptionsBuilder<LatelyDbContext>()
            .UseNpgsql(builder.ConnectionString)
            .Options;

        return new LatelyDbContext(options);
    }
}
