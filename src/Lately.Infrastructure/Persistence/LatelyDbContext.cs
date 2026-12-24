using Lately.Domain.Follows;
using Lately.Domain.Profiles;
using Lately.Domain.Users;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lately.Infrastructure.Persistence;

public class LatelyDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public LatelyDbContext(DbContextOptions<LatelyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Profile> Profiles => Set<Profile>();

    public DbSet<Follow> Follows => Set<Follow>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(LatelyDbContext).Assembly);
        builder.RenameIdentityTables();
    }
}
