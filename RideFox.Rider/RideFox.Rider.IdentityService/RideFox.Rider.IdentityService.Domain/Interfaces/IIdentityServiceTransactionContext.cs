namespace RideFox.Rider.IdentityService.Domain.Interfaces;

public interface IIdentityServiceTransactionContext : IAsyncDisposable
{
    Task Begin(CancellationToken cancellationToken = default);
    Task Commit(CancellationToken cancellationToken = default);
    Task Rollback(CancellationToken cancellationToken = default);
}
