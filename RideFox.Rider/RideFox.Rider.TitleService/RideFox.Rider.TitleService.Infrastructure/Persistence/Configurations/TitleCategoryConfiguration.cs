using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class TitleCategoryConfiguration : IEntityTypeConfiguration<TitleCategory>
{
    public void Configure(EntityTypeBuilder<TitleCategory> builder)
    {
        builder.HasKey(x => new {x.TitleId, x.CategoryId});

        builder.HasOne(x => x.Title)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.TitleId)
            .IsRequired();

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Titles)
            .HasForeignKey(x => x.CategoryId)
            .IsRequired();
    }
}
