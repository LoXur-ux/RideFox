using RideFox.Common.Common.Domain;

namespace RideFox.Rider.IdentityService.Domain.Entities;

public class Permission : Entity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

    public virtual ICollection<RolePermission> Roles { get; set; }
    public virtual ICollection<UserPermission> Users { get; set; }

    public Permission()
    {
        Roles = new HashSet<RolePermission>();
        Users = new HashSet<UserPermission>();
    }
}
