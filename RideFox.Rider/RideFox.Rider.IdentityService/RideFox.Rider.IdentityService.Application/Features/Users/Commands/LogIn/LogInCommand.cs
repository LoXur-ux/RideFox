using CSharpFunctionalExtensions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Authtorization.Interfaces;
using RideFox.Common.Authtorization.Models;
using RideFox.Common.Common.Extensions;
using RideFox.Common.Common.Feature;
using RideFox.Common.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Entities;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.Users.Commands.LogIn;

public record LogInCommand(string Input, string Password) : ICommand<LogInCommandResponse>;

public record LogInCommandResponse(string Token);

public record LogInCommandHandler : ICommandHandler<LogInCommand, LogInCommandResponse>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly ITokenCreator _tokenCreator;
    private readonly ILogger<LogInCommandHandler> _logger;

    public LogInCommandHandler(IIdentityServiceDbContext context, ITokenCreator tokenCreator, ILogger<LogInCommandHandler> logger)
    {
        _context = context;
        _tokenCreator = tokenCreator;
        _logger = logger;
    }

    public async Task<Result<LogInCommandResponse, Error>> Handle(LogInCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var users = _context.Users
                .Include(x => x.Tokens)
                .Select(x => new { x.Id, x.Login, x.Email, x.PasswordHash, x.Tokens });

            var user = request.Input.Contains('@')
                ? await users.FirstOrDefaultAsync(x => x.Email == request.Input && x.PasswordHash == request.Password, cancellationToken)
                : await users.FirstOrDefaultAsync(x => x.Login == request.Input && x.PasswordHash == request.Password, cancellationToken);

            if (user is null)
            {
                return new UserNotFound();
            }

            var token = new Token
            {
                Subject = user.Id,
                Issuer = "RideFox.Rider.IdentityService",
                Audience = "RideFox.Rider.Client",
                IssuedAt = DateTime.UtcNow,
                Expiration = DateTime.UtcNow.AddDays(21)
            };

            token.Value = _tokenCreator.Create(token.Adapt<TokenOptions>());

            user.Tokens.Add(token);

            return new LogInCommandResponse(token.Value);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknownError("Ошибка авторизации", ex));
        }
    }
}