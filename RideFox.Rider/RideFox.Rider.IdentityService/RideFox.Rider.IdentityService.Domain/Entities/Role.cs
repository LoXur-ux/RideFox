using RideFox.Common.Domain;

namespace RideFox.Rider.IdentityService.Domain.Entities;

public class Role : Entity
{
    public string Name { get; set; } = null!;
    public virtual ICollection<UserRole> Users { get; set; }

    public Role()
    {
        Users = new HashSet<UserRole>();
    }
}
