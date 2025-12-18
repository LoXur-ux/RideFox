using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class TitleConfiguration : IEntityTypeConfiguration<Title>
{
    public void Configure(EntityTypeBuilder<Title> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(x => x.Author)
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(x => x.TypeId);
        builder.HasOne(x => x.Type)
            .WithMany(x => x.Titles)
            .HasForeignKey(x => x.TypeId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValue(DateTime.UtcNow)
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .IsRequired();

        builder.HasMany(x => x.Scores)
            .WithOne(x => x.Title)
            .HasForeignKey(x => x.TitleId);

        builder.HasMany(x => x.Tags)
            .WithOne(x => x.Title)
            .HasForeignKey(x => x.TitleId)
            .IsRequired();

        builder.HasMany(x => x.Collections)
            .WithOne(x => x.Title)
            .HasForeignKey(x => x.TitleId);

        builder.HasMany(x => x.Categories)
            .WithOne(x => x.Title)
            .HasForeignKey(x => x.TitleId)
            .IsRequired();
    }
}
