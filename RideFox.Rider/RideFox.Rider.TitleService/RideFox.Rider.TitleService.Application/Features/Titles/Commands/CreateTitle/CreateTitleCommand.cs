using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Application.Features.Titles.Commands.CreateTitle;

public record CreateTitleCommand(Guid UserId, string Name, string Desc, string Author, Guid TypeId) : ICommand<CreateTitleCommandResponse>;

public record CreateTitleCommandResponse(Guid Id);

public class CreateTitleCommandHandler : ICommandHandler<CreateTitleCommand, CreateTitleCommandResponse>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<CreateTitleCommandHandler> _logger;

    public CreateTitleCommandHandler(ITitleServiceDbContext context, ILogger<CreateTitleCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<CreateTitleCommandResponse,Error>> Handle(CreateTitleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var alreadyExist = await _context.Titles.AnyAsync(x =>
                x.Name == request.Name &&
                x.Author == request.Author &&
                x.TypeId == request.TypeId, cancellationToken);

            if (alreadyExist)
            {
                return new AlreadyExistError(
                    KeyValuePair.Create(nameof(request.Name), request.Name),
                    KeyValuePair.Create(nameof(request.Author), request.Author),
                    KeyValuePair.Create(nameof(request.TypeId), request.TypeId.ToString()));
            }

            var title = new Title
            {
                Name = request.Name,
                Description = request.Desc,
                Author = request.Author,
                TypeId = request.TypeId,

                CreatedByUserId = request.UserId,
                CreatedAt = DateTime.UtcNow,
            };

            title = _context.Titles.Add(title).Entity;
            await _context.SaveChanges(cancellationToken);

            return new CreateTitleCommandResponse(title.Id);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError("Ошибка создания нового произведения", ex), request);
        }
    }
}