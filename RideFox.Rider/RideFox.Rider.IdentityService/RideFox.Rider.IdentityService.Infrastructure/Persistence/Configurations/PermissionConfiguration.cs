using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Common.Common.Domain.Abstracts;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

public class PermissionConfiguration : EntityTypeConfiguration<Permission>
{
    public override void ConfigureEntity(EntityTypeBuilder<Permission> builder)
    {
        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2048)
            .IsRequired();
    }
}
