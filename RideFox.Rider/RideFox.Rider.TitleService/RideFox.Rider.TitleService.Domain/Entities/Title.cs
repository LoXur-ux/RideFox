using RideFox.Common.Domain;

namespace RideFox.Rider.TitleService.Domain.Entities;

public class Title : Entity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Author { get; set; } = null!;

    public Guid TypeId { get; set; }
    public virtual TitleType Type { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }

    public decimal Score { get; set; }

    public virtual ICollection<Score> Scores { get; set; } = new HashSet<Score>();
    public virtual ICollection<TitleTag> Tags { get; set; } = new HashSet<TitleTag>();
    public virtual ICollection<Collection> Collections { get; set; } = new HashSet<Collection>();
    public virtual ICollection<TitleCategory> Categories { get; set; } = new HashSet<TitleCategory>();
}
