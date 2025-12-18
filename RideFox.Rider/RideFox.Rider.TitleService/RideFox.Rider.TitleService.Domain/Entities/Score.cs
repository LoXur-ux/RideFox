using RideFox.Common.Domain;

namespace RideFox.Rider.TitleService.Domain.Entities;

public class Score
{
    public Guid TitleId { get; set; }
    public virtual Title Title { get; set; } = null!;

    public Guid UserId { get; set; }

    public decimal Value { get; set; }
    public DateTime ScoredAt { get; set; }
}
