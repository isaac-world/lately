using Lately.Domain.Profiles;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lately.Infrastructure.Persistence.Configurations;

public sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("profiles");

        builder.HasKey(profile => profile.Id);

        builder.Property(profile => profile.DisplayName)
            .HasMaxLength(Profile.MaxDisplayNameLength)
            .IsRequired();

        builder.Property(profile => profile.Handle)
            .HasMaxLength(Profile.MaxHandleLength)
            .IsRequired();

        builder.Property(profile => profile.Bio)
            .HasMaxLength(Profile.MaxBioLength);

        builder.Property(profile => profile.CreatedAt)
            .IsRequired();

        builder.Property(profile => profile.UpdatedAt)
            .IsRequired();

        builder.HasIndex(profile => profile.UserId)
            .IsUnique()
            .HasDatabaseName("ix_profiles_user_id");

        builder.HasIndex(profile => profile.Handle)
            .IsUnique()
            .HasDatabaseName("ix_profiles_handle");
    }
}
