using Lately.Domain.Follows;
using Lately.Domain.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lately.Infrastructure.Persistence.Configurations;

public sealed class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public const string NoSelfFollowConstraintName = "ck_follows_no_self_follow";

    public void Configure(EntityTypeBuilder<Follow> builder)
    {
        builder.ToTable(
            "follows",
            table => table.HasCheckConstraint(
                NoSelfFollowConstraintName,
                "\"FollowerUserId\" <> \"FollowedUserId\""));

        builder.HasKey(follow => new { follow.FollowerUserId, follow.FollowedUserId });

        builder.Property(follow => follow.CreatedAt)
            .IsRequired();

        builder.HasIndex(follow => follow.FollowedUserId)
            .HasDatabaseName("ix_follows_followed_user_id");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(follow => follow.FollowerUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(follow => follow.FollowedUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
