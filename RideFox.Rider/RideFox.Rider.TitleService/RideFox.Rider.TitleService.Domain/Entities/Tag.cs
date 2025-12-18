using RideFox.Common.Domain;

namespace RideFox.Rider.TitleService.Domain.Entities;

public class Tag : Entity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

    public ICollection<TitleTag> Titles { get; set; } = new HashSet<TitleTag>();
}
