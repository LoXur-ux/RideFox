using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Common.Common.Domain.Abstracts;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Enums;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

internal class UserConfiguration : EntityTypeConfiguration<User>
{
    public override void ConfigureEntity(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(u => u.Login)
            .IsUnique();

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(u => u.Status)
            .HasDefaultValue(AccountStatus.Active)
            .IsRequired();

        builder.Property(u => u.BirthDate);
        builder.Property(u => u.AvatarUrl);

        builder.Property(u => u.CreatedAt)
            .HasDefaultValueSql("now()")
            .IsRequired();

        builder.Property(u => u.LastUpdatedAt);
        builder.Property(u => u.LastLoginAt);
    }
}
