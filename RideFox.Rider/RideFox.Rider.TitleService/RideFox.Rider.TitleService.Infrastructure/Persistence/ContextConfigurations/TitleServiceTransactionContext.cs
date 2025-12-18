using RideFox.Common.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence.ContextConfigurations;

public class TitleServiceTransactionContext : ITransactionContext
{
    public Task Begin(CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task Commit(CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public ValueTask DisposeAsync() => throw new NotImplementedException();
    public Task Rollback(CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task SaveChanges(CancellationToken cancellationToken = default) => throw new NotImplementedException();
}
