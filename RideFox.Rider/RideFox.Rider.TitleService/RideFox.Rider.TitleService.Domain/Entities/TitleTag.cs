namespace RideFox.Rider.TitleService.Domain.Entities;

public class TitleTag
{
    public Guid TitleId { get; set; }
    public virtual Title Title { get; set; } = null!;

    public Guid TagId { get; set; }
    public virtual Tag Tag { get; set; } = null!;
}
