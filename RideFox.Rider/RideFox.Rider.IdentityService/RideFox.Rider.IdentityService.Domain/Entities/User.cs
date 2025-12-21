using RideFox.Common.Common.Domain;
using RideFox.Rider.IdentityService.Domain.Enums;

namespace RideFox.Rider.IdentityService.Domain.Entities;

public class User : Entity
{
    public string Login { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public AccountStatus Status { get; set; }

    public DateTime? BirthDate { get; set; }
    public string? AvatarUrl { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public Guid VerifyCodeId { get; set; }
    public virtual VerifyCode VerifyCode { get; set; } = null!;

    public virtual ICollection<UserRole> Roles { get; set; }
    public virtual ICollection<Token> Tokens { get; set; }
    public virtual ICollection<UserPermission> Permissions { get; set; }

    public User()
    {
        Roles = new HashSet<UserRole>();
        Tokens = new HashSet<Token>();
        Permissions = new HashSet<UserPermission>();
    }
}
