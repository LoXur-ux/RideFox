using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.ValueGeneration;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

internal class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(ur => new { ur.UserId, ur.RoleId });

        builder.Property(x => x.UserId)
            .HasValueGenerator<NpgsqlSequentialGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RoleId)
            .HasValueGenerator<NpgsqlSequentialGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        builder.HasOne(ur => ur.User)
            .WithMany(u => u.Roles)
            .HasForeignKey(ur => ur.UserId)
            .IsRequired();

        builder.HasOne(ur => ur.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(ur => ur.RoleId)
            .IsRequired();

        builder.Property(ur => ur.AssignedAt)
            .HasDefaultValueSql("now()")
            .IsRequired();
    }
}
