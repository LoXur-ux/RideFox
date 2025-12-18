using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class CollectionConfigurations : IEntityTypeConfiguration<Collection>
{
    public void Configure(EntityTypeBuilder<Collection> builder)
    {
        builder.HasKey(x => new { x.TitleId, x.CollectionId });

        builder.HasOne(x => x.Title)
            .WithMany(x => x.Collections)
            .HasForeignKey(x => x.TitleId);
    }
}
