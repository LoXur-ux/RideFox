using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Common.Common.Domain.Abstracts;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

public class VerifyCodeConfiguration : EntityTypeConfiguration<VerifyCode>
{
    public override void ConfigureEntity(EntityTypeBuilder<VerifyCode> builder)
    {
        builder.Property(x => x.Code)
            .HasMaxLength(6)
            .IsRequired();

        builder.Property(x => x.IsVerify)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.Expiration)
            .IsRequired();

        builder.Property(x => x.IssuedAt)
            .HasDefaultValueSql("now()")
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithOne(x => x.VerifyCode)
            .HasForeignKey<VerifyCode>(x => x.UserId)
            .HasPrincipalKey<User>(x => x.VerifyCodeId);
    }
}
