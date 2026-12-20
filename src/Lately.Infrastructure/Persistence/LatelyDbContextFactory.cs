using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Lately.Infrastructure.Persistence;

public sealed class LatelyDbContextFactory : IDesignTimeDbContextFactory<LatelyDbContext>
{
    public const string LocalConnectionString =
        "Host=localhost;Port=5432;Database=lately;Username=lately;Password=lately";

    public LatelyDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? LocalConnectionString;

        var options = new DbContextOptionsBuilder<LatelyDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new LatelyDbContext(options);
    }
}
