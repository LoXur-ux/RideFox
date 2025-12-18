using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class TitleTypeConfiguration : IEntityTypeConfiguration<TitleType>
{
    public void Configure(EntityTypeBuilder<TitleType> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2048)
            .IsRequired();

        builder.HasMany(x => x.Titles)
            .WithOne(x => x.Type)
            .HasForeignKey(x => x.TypeId)
            .IsRequired();
    }
}
