using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Domain.Interfaces;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Application.Features.Tags.Commands.SetTegsToTitle;

public record SetTegsToTitleCommand(Guid TitleId, ICollection<Guid> TagsId) : ICommand;

public class SetTagsToTitleCommandHandler : ICommandHandler<SetTegsToTitleCommand>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ITransactionContext _transaction;
    private readonly ILogger<SetTagsToTitleCommandHandler> _logger;

    public SetTagsToTitleCommandHandler(ITitleServiceDbContext context, ITransactionContext transaction, ILogger<SetTagsToTitleCommandHandler> logger)
    {
        _context = context;
        _transaction = transaction;
        _logger = logger;
    }

    public async Task<UnitResult<Error>> Handle(SetTegsToTitleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var tags = await _context.TitleTags
                .Where(x => x.TitleId == request.TitleId)
                .ToListAsync(cancellationToken);

            await _transaction.Begin(cancellationToken);

            _context.TitleTags.RemoveRange(tags);
            await _context.SaveChanges(cancellationToken);

            _context.TitleTags.AddRange(request.TagsId.Select(tagId => new TitleTag
            {
                TitleId = request.TitleId,
                TagId = tagId
            }));

            await _context.SaveChanges(cancellationToken);
            await _transaction.Commit(cancellationToken);

            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            await _transaction.Rollback(cancellationToken);

            return _logger.Error(new UnknowError($"Не удалось установить теги для тайтла {request.TitleId}", ex), request);
        }
    }
}
