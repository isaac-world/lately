using Microsoft.EntityFrameworkCore;

namespace Lately.Infrastructure.Persistence;

public class LatelyDbContext : DbContext
{
    public LatelyDbContext(DbContextOptions<LatelyDbContext> options)
        : base(options)
    {
    }
}
