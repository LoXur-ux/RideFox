using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Interfaces;

namespace RideFox.Rider.TitleService.Application.Features.Titles.Queries.GetTitleById;

public record GetTitleByIdQuery(Guid Id) : IQuery<GetTitleByIdQueryResponse>;

public class GetTitleByIdQueryHandler : IQueryHandler<GetTitleByIdQuery, GetTitleByIdQueryResponse>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<GetTitleByIdQueryHandler> _logger;

    public GetTitleByIdQueryHandler(ITitleServiceDbContext context, ILogger<GetTitleByIdQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetTitleByIdQueryResponse, Error>> Handle(GetTitleByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var title = await _context.Titles
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new TitleTempModel(
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Score,
                    x.Author,
                    x.CreatedByUserId,
                    x.CreatedAt
                )).FirstOrDefaultAsync(cancellationToken);

            if (title is null)
            {
                return new NotFoundError(nameof(request.Id), request.Id.ToString());
            }

            var categories = await _context.TitleCategories
                .AsNoTracking()
                .Where(x => x.TitleId == request.Id)
                .Select(x => new GetTitleByIdQueryResponseValuesEntityName(x.Category.Id, x.Category.Name, x.Category.Description))
                .ToListAsync(cancellationToken);

            var tags = await _context.TitleTags
                .AsNoTracking()
                .Where(x => x.TitleId == request.Id)
                .Select(x => new GetTitleByIdQueryResponseValuesEntityName(x.Tag.Id, x.Tag.Name, x.Tag.Description))
                .ToListAsync(cancellationToken);

            return new GetTitleByIdQueryResponse(
                title.Id,
                title.Name,
                title.Description,
                title.Score,
                title.Author,
                title.CreatedByUserId,
                title.CreatedAt,
                categories,
                tags);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError($"Не удалось получить тайтл по id={request.Id}", ex), request);
        }

    }

    private record TitleTempModel(
        Guid Id,
        string Name,
        string Description,
        decimal Score,
        string Author,
        Guid CreatedByUserId,
        DateTime CreatedAt);
}
