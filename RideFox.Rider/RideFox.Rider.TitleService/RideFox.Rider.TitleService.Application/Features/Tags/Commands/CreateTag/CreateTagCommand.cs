using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Application.Features.Tags.Commands.CreateTag;

public record CreateTagCommand(string Name, string Desc) : ICommand<CreateTagCommandResponse>;

public record CreateTagCommandResponse(Guid Id, string Name, string Description);

public class CreateTagCommandHandler : ICommandHandler<CreateTagCommand, CreateTagCommandResponse>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<CreateTagCommandHandler> _logger;

    public CreateTagCommandHandler(ITitleServiceDbContext context, ILogger<CreateTagCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<CreateTagCommandResponse, Error>> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var isExist = await _context.Tags.AnyAsync(x => x.Name == request.Name, cancellationToken);
            if (isExist)
            {
                return new AlreadyExistError(nameof(request.Name), request.Name);
            }

            var tag = _context.Tags
                .Add(new Tag
                {
                    Name = request.Name,
                    Description = request.Desc
                })
                .Entity;

            await _context.SaveChanges(cancellationToken);

            return new CreateTagCommandResponse(tag.Id, tag.Name, tag.Description);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError("Не удалось создать новый тег", ex), request);
        }
    }
}