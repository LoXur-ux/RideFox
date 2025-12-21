using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Common.Extensions;
using RideFox.Common.Common.Feature;
using RideFox.Common.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.Users.Commands.LogOut;

public record LogOutCommand(Guid UserId, Guid TokenId, string? Token) : ICommand;

public class LogOutCommandHandler : ICommandHandler<LogOutCommand>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly ILogger<LogOutCommandHandler> _logger;

    public LogOutCommandHandler(IIdentityServiceDbContext context, ILogger<LogOutCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UnitResult<Error>> Handle(LogOutCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var token = await _context.Tokens.FirstOrDefaultAsync(x => x.Id == request.TokenId, cancellationToken);
            if (token is null)
            {
                return new EntityNotFound(nameof(token), "Id", request.TokenId.ToString());
            }

            _context.Tokens.Remove(token);

            await _context.SaveChanges(cancellationToken);

            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknownError("Ошибка удаления токена при выходе из системы.", ex));
        }
    }
}
