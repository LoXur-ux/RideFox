using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2048)
            .IsRequired();

        builder.HasMany(x => x.Titles)
            .WithOne(x => x.Tag)
            .HasForeignKey(x => x.TagId)
            .IsRequired();
    }
}
