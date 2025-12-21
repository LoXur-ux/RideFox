using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.ValueGeneration;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
{
    public void Configure(EntityTypeBuilder<UserPermission> builder)
    {
        builder.HasKey(x => new { x.UserId, x.PermissionId });

        builder.Property(x => x.UserId)
            .HasValueGenerator<NpgsqlSequentialGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.PermissionId)
            .HasValueGenerator<NpgsqlSequentialGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        builder.HasOne(up => up.User)
            .WithMany(u => u.Permissions)
            .HasForeignKey(up => up.UserId);

        builder.HasOne(up => up.Permission)
            .WithMany(p => p.Users)
            .HasForeignKey(up => up.PermissionId);
    }
}
