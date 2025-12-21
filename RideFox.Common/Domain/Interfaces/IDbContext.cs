using Microsoft.EntityFrameworkCore.Infrastructure;

namespace RideFox.Common.Common.Domain.Interfaces;

public interface IDbContext
{
    DatabaseFacade Database { get; }
    Task<int> SaveChanges(CancellationToken cancellationToken = default);
}
