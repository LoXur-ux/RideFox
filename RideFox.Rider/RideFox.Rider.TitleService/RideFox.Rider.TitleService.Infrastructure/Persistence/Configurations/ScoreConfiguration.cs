using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.Configurations;

public class ScoreConfiguration : IEntityTypeConfiguration<Score>
{
    public void Configure(EntityTypeBuilder<Score> builder)
    {
        builder.HasKey(x => new { x.UserId, x.TitleId });

        builder.HasOne(x => x.Title)
            .WithMany(x => x.Scores)
            .HasForeignKey(x => x.TitleId);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Value)
            .IsRequired();

        builder.Property(x => x.ScoredAt)
            .HasDefaultValue(DateTime.UtcNow)
            .IsRequired();
    }
}
