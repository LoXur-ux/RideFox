using RideFox.Common.Domain;

namespace RideFox.Rider.TitleService.Domain.Entities;

public class Category : Entity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

    public virtual ICollection<TitleCategory> Titles { get; set; } = new HashSet<TitleCategory>();
}
