using Microsoft.EntityFrameworkCore;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.ContextConfigurations;

public class IdentityServiceDbContext : DbContext, IIdentityServiceDbContext
{
    public DbSet<Role> Roles { get; set; }
    public DbSet<Token> Tokens { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<VerifyCode> VerifyCodes { get; set; }

    public IdentityServiceDbContext(DbContextOptions<IdentityServiceDbContext> options)
        : base(options)
    {
        var cancelationTokenSource = new CancellationTokenSource();
        Database.EnsureCreatedAsync(cancelationTokenSource.Token);
        Database.MigrateAsync(cancelationTokenSource.Token);
    }

    public async Task SaveChanges(CancellationToken cancellationToken)
    {
        await SaveChangesAsync(cancellationToken);
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityServiceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
