using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using RideFox.Common.Common.Extensions;
using RideFox.Common.Common.Feature;
using RideFox.Common.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Enums;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(string Login, string Email, string PasswordHash) : ICommand<CreateUserCommandResponse>;

public record CreateUserCommandResponse(Guid Id);

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, CreateUserCommandResponse>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(IIdentityServiceDbContext context, ILogger<CreateUserCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<CreateUserCommandResponse, Error>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = new User
            {
                Login = request.Login,
                Email = request.Email,
                PasswordHash = request.PasswordHash,

                Status = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow,
            };

            user = _context.Users.Add(user).Entity;

            await _context.SaveChanges(cancellationToken);

            return new CreateUserCommandResponse(user.Id);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknownError("Ошибка создания пользователя", ex));
        }
    }
}
