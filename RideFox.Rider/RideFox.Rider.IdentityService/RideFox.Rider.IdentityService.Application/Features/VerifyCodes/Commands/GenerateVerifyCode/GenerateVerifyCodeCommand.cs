using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using RideFox.Common.Common.Extensions;
using RideFox.Common.Common.Feature;
using RideFox.Common.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.VerifyCodes.Commands.GenerateVerifyCode;

public record GenerateVerifyCodeCommand(Guid UserId) : ICommand<GenerateVerifyCodeCommandResponse>;

public record GenerateVerifyCodeCommandResponse(string Code, DateTime Expiration);

public class GenerateVerifyCodeCommandHandler : ICommandHandler<GenerateVerifyCodeCommand, GenerateVerifyCodeCommandResponse>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly ILogger<GenerateVerifyCodeCommandHandler> _logger;

    public GenerateVerifyCodeCommandHandler(IIdentityServiceDbContext context, ILogger<GenerateVerifyCodeCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GenerateVerifyCodeCommandResponse, Error>> Handle(GenerateVerifyCodeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var code = new VerifyCode
            {
                Code = new Random().Next(100000, 999999).ToString(),
                IsVerify = false,
                Expiration = DateTime.UtcNow.AddMinutes(20),
                UserId = request.UserId
            };

            code = _context.VerifyCodes.Add(code).Entity;

            await _context.SaveChanges(cancellationToken);

            return new GenerateVerifyCodeCommandResponse(code.Code, code.Expiration);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknownError("Ошибка создания кода верификации", ex));
        }
    }
}
