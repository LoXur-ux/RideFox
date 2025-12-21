using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Common.Common.Domain.Abstracts;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

internal class TokenConfiguration : EntityTypeConfiguration<Token>
{
    public override void ConfigureEntity(EntityTypeBuilder<Token> builder)
    {
        builder.Property(t => t.Value)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(256);

        builder.HasOne(t => t.SubjectUser)
            .WithMany(u => u.Tokens)
            .HasForeignKey(t => t.Subject);

        builder.Property(t => t.Issuer)
            .IsRequired();

        builder.Property(t => t.Audience)
            .IsRequired();

        builder.Property(t => t.Expiration)
            .IsRequired();

        builder.Property(t => t.IssuedAt)
            .HasDefaultValueSql("now()")
            .IsRequired();
    }
}
