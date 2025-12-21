using Microsoft.EntityFrameworkCore.Storage;
using RideFox.Common.Common.Domain.Interfaces;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence.ContextConfigurations;

internal class IdentityServiceTransactionContext : ITransactionContext
{
    private readonly IIdentityServiceDbContext _context;

    public IdentityServiceTransactionContext(IIdentityServiceDbContext context) => _context = context;

    private IDbContextTransaction? _transaction;
    private bool _disposed;

    public async Task Begin(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            return;
        }

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task Commit(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            return;

        try
        {
            await _context.SaveChanges(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransaction(cancellationToken);
        }
    }

    public async Task Rollback(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await DisposeTransaction(cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_transaction is not null)
        {
            await Rollback();
        }
    }

    private async Task DisposeTransaction(CancellationToken cancellationToken)
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task SaveChanges(CancellationToken cancellationToken = default)
    {
        if(_transaction is null)
        {
            return;
        }

        try
        {
            await _context.SaveChanges(cancellationToken);
        }
        catch
        {
            await _transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
