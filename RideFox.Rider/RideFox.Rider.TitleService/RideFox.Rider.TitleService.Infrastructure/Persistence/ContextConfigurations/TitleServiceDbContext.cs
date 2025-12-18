using Microsoft.EntityFrameworkCore;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.ContextConfigurations;

public class TitleServiceDbContext : DbContext, ITitleServiceDbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Collection> Collections { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Title> Titles { get; set; }
    public DbSet<TitleCategory> TitleCategories { get; set; }
    public DbSet<TitleTag> TitleTags { get; set; }
    public DbSet<TitleType> TitleTypes { get; set; }
    public DbSet<Score> Scores { get; set; }

    public TitleServiceDbContext(DbContextOptions<TitleServiceDbContext> options) : base(options)
    {
        var token = new CancellationTokenSource();
        Database.EnsureCreatedAsync(token.Token);
        Database.MigrateAsync(token.Token);
    }

    public async Task SaveChanges(CancellationToken cancellationToken = default)
    {
        await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TitleServiceDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
