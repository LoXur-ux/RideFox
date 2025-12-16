using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.Configurations;

public class VerifyCodeConfiguration : IEntityTypeConfiguration<VerifyCode>
{
    public void Configure(EntityTypeBuilder<VerifyCode> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.IsVerify)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithOne(x => x.VerifyCode)
            .HasForeignKey<VerifyCode>(x => x.UserId)
            .HasForeignKey<User>(x => x.VerifyCodeId);
    }
}
