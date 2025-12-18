namespace RideFox.Rider.TitleService.Domain.Entities;

public class Collection
{
    public Guid TitleId { get; set; }
    public virtual Title Title { get; set; } = null!;
    
    public Guid CollectionId { get; set; }
}
