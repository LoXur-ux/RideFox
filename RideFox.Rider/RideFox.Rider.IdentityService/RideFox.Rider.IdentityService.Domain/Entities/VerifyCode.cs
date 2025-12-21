using RideFox.Common.Common.Domain;

namespace RideFox.Rider.IdentityService.Domain.Entities;

public class VerifyCode : Entity
{
    public string Code { get; set; } = null!;
    public bool IsVerify { get; set; }
    public DateTime Expiration { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime? VerifyedDate { get; set; }

    public Guid UserId { get; set; }
    public virtual User User { get; set; } = null!;
}
