using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class TitleTagConfiguration : IEntityTypeConfiguration<TitleTag>
{
    public void Configure(EntityTypeBuilder<TitleTag> builder)
    {
        builder.HasKey(x => new { x.TitleId, x.TagId });

        builder.HasOne(x => x.Title)
            .WithMany(x => x.Tags)
            .HasForeignKey(x => x.TitleId)
            .IsRequired();

        builder.HasOne(x => x.Tag)
            .WithMany(x => x.Titles)
            .HasForeignKey(x => x.TagId)
            .IsRequired();
    }
}
