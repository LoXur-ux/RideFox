using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Domain.Interfaces;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.Roles.Commands.SetRolesToUser;

public record SetRolesToUserCommand(Guid UserId, ICollection<Guid> NewRolesId) : ICommand;

public class SetRolesToUserCommandHandler : ICommandHandler<SetRolesToUserCommand>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly IIdentityServiceTransactionContext _transaction;
    private readonly ILogger<SetRolesToUserCommandHandler> _logger;

    public SetRolesToUserCommandHandler(
        IIdentityServiceDbContext context,
        IIdentityServiceTransactionContext transaction,
        ILogger<SetRolesToUserCommandHandler> logger)
    {
        _context = context;
        _transaction = transaction;
        _logger = logger;
    }

    public async Task<UnitResult<Error>> Handle(SetRolesToUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _transaction.Begin(cancellationToken);

            var roles = await _context.UserRoles
                .Where(x => x.UserId == request.UserId)
                .ToListAsync(cancellationToken);

            if (roles.Count > 0)
            {
                _context.UserRoles.RemoveRange(roles);
                await _context.SaveChanges(cancellationToken);
            }

            var newRoles = request.NewRolesId.Select(x => new UserRole
            {
                UserId = request.UserId,
                RoleId = x,
                AssignedAt = DateTime.UtcNow
            });

            await _context.SaveChanges(cancellationToken);
            await _transaction.Commit(cancellationToken);

            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            await _transaction.Rollback(cancellationToken);

            return _logger.Error(new UnknownError("Ошибка установки ролей пользователя", ex));
        }
    }
}