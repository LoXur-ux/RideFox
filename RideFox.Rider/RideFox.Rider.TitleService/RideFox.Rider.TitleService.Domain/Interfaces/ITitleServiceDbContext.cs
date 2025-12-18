using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using RideFox.Rider.TitleService.Domain.Entities;

namespace RideFox.Rider.TitleService.Domain.Interfaces;

public interface ITitleServiceDbContext
{
    DbSet<Category> Categories { get; set; }
    DbSet<Collection> Collections { get; set; }
    DbSet<Tag> Tags { get; set; }
    DbSet<Title> Titles { get; set; }
    DbSet<TitleCategory> TitleCategories { get; set; }
    DbSet<TitleTag> TitleTags { get; set; }
    DbSet<TitleType> TitleTypes { get; set; }
    DbSet<Score> Scores { get; set; }

    DatabaseFacade Database { get; }

    Task SaveChanges(CancellationToken cancellationToken = default);
}
