using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

internal class TokenConfiguration : IEntityTypeConfiguration<Token>
{
    public void Configure(EntityTypeBuilder<Token> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Value)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasMaxLength(256);

        builder.HasOne(t => t.SubjectUser)
            .WithMany(u => u.Tokens)
            .HasForeignKey(t => t.Subject)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(t => t.Issuer)
            .IsRequired();

        builder.Property(t => t.Audience)
            .IsRequired();

        builder.Property(t => t.Expiration)
            .IsRequired();

        builder.Property(t => t.IssuedAt)
            .IsRequired();
    }
}
