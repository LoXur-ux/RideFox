using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Common.Common.Domain.Abstracts;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

internal class RoleConfiguration : EntityTypeConfiguration<Role>
{
    public override void ConfigureEntity(EntityTypeBuilder<Role> builder)
    {
        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(r => r.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(r => r.Description)
            .HasMaxLength(2048)
            .IsRequired();
    }
}
