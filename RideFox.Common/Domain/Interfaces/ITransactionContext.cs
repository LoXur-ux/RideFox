namespace RideFox.Common.Common.Domain.Interfaces;

public interface ITransactionContext : IAsyncDisposable
{
    Task Begin(CancellationToken cancellationToken = default);
    Task Commit(CancellationToken cancellationToken = default);
    Task Rollback(CancellationToken cancellationToken = default);

    Task SaveChanges(CancellationToken cancellationToken = default);
}
