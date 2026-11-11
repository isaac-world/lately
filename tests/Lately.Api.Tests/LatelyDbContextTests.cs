using Lately.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace Lately.Api.Tests;

public class LatelyDbContextTests
{
    [Fact]
    public void Accepts_a_postgres_connection_string()
    {
        const string connectionString =
            "Host=localhost;Port=5432;Database=lately;Username=lately;Password=lately";

        var options = new DbContextOptionsBuilder<LatelyDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        using var context = new LatelyDbContext(options);

        Assert.Equal(connectionString, context.Database.GetConnectionString());
    }
}
