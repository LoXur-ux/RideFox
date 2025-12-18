using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;
using System.Linq.Expressions;

namespace RideFox.Rider.TitleService.Application.Features.Tags.Queries.GetTags;

public class GetTagsQueryHandler : IQueryHandler<GetTagsQuery, GetTagsQueryResponse>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<GetTagsQueryHandler> _logger;

    public GetTagsQueryHandler(ITitleServiceDbContext context, ILogger<GetTagsQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetTagsQueryResponse, Error>> Handle(GetTagsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var result = request.Filter is null && string.IsNullOrWhiteSpace(request.Filter?.Name)
                ? await GetAllTags(cancellationToken)
                : await GetTagsByFilter(request.Filter, cancellationToken);

            return new GetTagsQueryResponse(result);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError("Не удалось получить теги", ex), request);
        }
        
    }

    private async Task<ICollection<GetTagsQueryResponseValue>> GetAllTags(CancellationToken cancellationToken)
    {
        return await _context.Tags
            .AsNoTracking()
            .Select(tag => new GetTagsQueryResponseValue(tag.Id, tag.Name, tag.Description))
            .ToListAsync(cancellationToken);
    }

    private async Task<ICollection<GetTagsQueryResponseValue>> GetTagsByFilter(GetTagsQueryFilter filter, CancellationToken cancellationToken)
    {
        Expression<Func<Tag, bool>> predicate = tag => tag.Name.Contains(filter.Name);

        return await _context.Tags
            .AsNoTracking()
            .Where(predicate)
            .Select(tag => new GetTagsQueryResponseValue(tag.Id, tag.Name, tag.Description))
            .ToListAsync(cancellationToken);
    }
}
