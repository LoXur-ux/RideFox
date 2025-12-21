using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Npgsql.EntityFrameworkCore.PostgreSQL.ValueGeneration;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.HasKey(x => new { x.RoleId, x.PermissionId });

        builder.Property(x => x.RoleId)
            .HasValueGenerator<NpgsqlSequentialGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.PermissionId)
            .HasValueGenerator<NpgsqlSequentialGuidValueGenerator>()
            .ValueGeneratedOnAdd();

        builder.HasOne(rp => rp.Role)
            .WithMany(r => r.Permissions)
            .HasForeignKey(rp => rp.RoleId);

        builder.HasOne(rp => rp.Permission)
            .WithMany(p => p.Roles)
            .HasForeignKey(rp => rp.PermissionId);
    }
}
