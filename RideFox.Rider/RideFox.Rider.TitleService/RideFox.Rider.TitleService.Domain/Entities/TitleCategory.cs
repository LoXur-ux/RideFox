namespace RideFox.Rider.TitleService.Domain.Entities;

public class TitleCategory
{
    public Guid TitleId { get; set; }
    public virtual Title Title { get; set; } = null!;

    public Guid CategoryId { get; set; }
    public virtual Category Category { get; set; } = null!;
}
