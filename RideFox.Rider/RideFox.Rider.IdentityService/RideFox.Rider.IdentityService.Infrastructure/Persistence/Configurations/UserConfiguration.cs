using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Enums;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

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
            .HasDefaultValue(DateTime.UtcNow)
            .IsRequired();

        builder.Property(u => u.LastUpdatedAt);
        builder.Property(u => u.LastLoginAt);

        builder.HasOne(u => u.VerifyCode)
            .WithOne(vc => vc.User)
            .HasForeignKey<User>(u => u.VerifyCodeId)
            .HasForeignKey<VerifyCode>(vc => vc.UserId)
            .IsRequired();

        builder.HasMany(u => u.Roles)
            .WithOne(ur => ur.User)
            .HasForeignKey(ur => ur.UserId)
            .IsRequired();

        builder.HasMany(u => u.Tokens)
            .WithOne(t => t.SubjectUser)
            .HasForeignKey(t => t.Subject)
            .IsRequired();
    }
}
