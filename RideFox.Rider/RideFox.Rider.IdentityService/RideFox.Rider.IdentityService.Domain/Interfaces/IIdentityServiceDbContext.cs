using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using RideFox.Common.Common.Domain.Interfaces;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Domain.Interfaces;

public interface IIdentityServiceDbContext : IDbContext
{
    DbSet<Role> Roles { get; set; }
    DbSet<Token> Tokens { get; set; }
    DbSet<User> Users { get; set; }
    DbSet<UserRole> UserRoles { get; set; }
    DbSet<VerifyCode> VerifyCodes { get; set; }
}
