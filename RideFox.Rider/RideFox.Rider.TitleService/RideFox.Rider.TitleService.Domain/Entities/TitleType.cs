using RideFox.Common.Domain;

namespace RideFox.Rider.TitleService.Domain.Entities;

public class TitleType : Entity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;

    public virtual ICollection<Title> Titles { get; set; } = new HashSet<Title>();
}
