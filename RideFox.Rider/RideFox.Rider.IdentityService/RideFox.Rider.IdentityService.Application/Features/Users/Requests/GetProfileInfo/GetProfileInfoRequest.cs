using CSharpFunctionalExtensions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Common.Extensions;
using RideFox.Common.Common.Feature;
using RideFox.Common.Common.Mediator;
using RideFox.Rider.IdentityService.Application.Errors;
using RideFox.Rider.IdentityService.Domain.Interfaces;

namespace RideFox.Rider.IdentityService.Application.Features.Users.Requests.GetProfileInfo;

public record GetProfileInfoRequest(Guid UserId) : IQuery<GetProfileInfoRequestResponse>;

public class GetProfileInfoRequestHandler : IQueryHandler<GetProfileInfoRequest, GetProfileInfoRequestResponse>
{
    private readonly IIdentityServiceDbContext _context;
    private readonly ILogger<GetProfileInfoRequestHandler> _logger;

    public GetProfileInfoRequestHandler(IIdentityServiceDbContext context, ILogger<GetProfileInfoRequestHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetProfileInfoRequestResponse, Error>> Handle(GetProfileInfoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _context.Users
                .Include(x => x.Roles)
                .ThenInclude(x => x.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.UserId, cancellationToken);

            if (user is null)
            {
                return new UserNotFound(request.UserId);
            }

            return user.Adapt<GetProfileInfoRequestResponse>();
        }
        catch(Exception ex)
        {
            return _logger.Error(new UnknownError("Ошибка получения информации о профиле пользователя", ex));
        }
    }
}