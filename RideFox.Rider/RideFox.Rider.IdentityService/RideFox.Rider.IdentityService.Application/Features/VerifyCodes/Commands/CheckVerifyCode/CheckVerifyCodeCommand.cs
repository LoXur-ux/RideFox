using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Common.Extensions;
using RideFox.Common.Common.Feature;
using RideFox.Common.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Enums;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.VerifyCodes.Commands.CheckVerifyCode;

public record CheckVerifyCodeCommand(Guid UserId, string Code) : ICommand;

public class CheckVerifyCodeCommandHandler
    : ICommandHandler<CheckVerifyCodeCommand>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly ILogger<CheckVerifyCodeCommandHandler> _logger;

    public CheckVerifyCodeCommandHandler(IIdentityServiceDbContext context, ILogger<CheckVerifyCodeCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UnitResult<Error>> Handle(CheckVerifyCodeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _context.Users
                .Include(x => x.VerifyCode)
                .FirstOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

            if (user is null)
            {
                return new UserNotFound(request.UserId);
            }

            if (DateTime.UtcNow > user.VerifyCode.Expiration)
            {
                return new VerifyCodeExpiredError();
            }

            if (request.Code != user.VerifyCode.Code)
            {
                return new InvalidVerifyCodeError();
            }

            user.Status = AccountStatus.Active;
            user.VerifyCode.IsVerify = true;
            user.VerifyCode.VerifyedDate = DateTime.UtcNow;

            await _context.SaveChanges(cancellationToken);

            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknownError("Ошибка подтверждения верификации", ex));
        }
        
    }
}