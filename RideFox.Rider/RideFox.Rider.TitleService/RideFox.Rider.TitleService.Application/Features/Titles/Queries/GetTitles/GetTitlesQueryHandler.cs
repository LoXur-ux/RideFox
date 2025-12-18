using CSharpFunctionalExtensions;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RideFox.Common.Extensions;
using RideFox.Common.Feature;
using RideFox.Common.Mediator;
using RideFox.Rider.TitleService.Application.Errors;
using RideFox.Rider.TitleService.Domain.Entities;
using RideFox.Rider.TitleService.Domain.Interfaces;
using System.Runtime.CompilerServices;

namespace RideFox.Rider.TitleService.Application.Features.Titles.Queries.GetTitles;

public class GetTitlesQueryHandler : IQueryHandler<GetTitlesQuery, GetTitlesQueryRespose>
{
    private readonly ITitleServiceDbContext _context;
    private readonly ILogger<GetTitlesQueryHandler> _logger;

    public GetTitlesQueryHandler(ITitleServiceDbContext context, ILogger<GetTitlesQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetTitlesQueryRespose, Error>> Handle(GetTitlesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var query = _context.Titles
                .AsQueryable()
                .AsExpandable()
                .AsNoTracking()
                .Where(x => x.TypeId == request.TypeId);

            query = ApplyFilters(query, request.Filter);
            query = ApplyOrderBy(query, request.OrderBy);

            var titles = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new TempTitleModel
                (
                    x.Id,
                    x.Name,
                    x.Description,
                    x.Score,
                    x.Author,
                    x.CreatedByUserId,
                    x.CreatedAt
                )).ToListAsync(cancellationToken);

            var result = await GetCategroiesAndTagsToTitles(titles, cancellationToken)
                .ToListAsync(cancellationToken);

            return new GetTitlesQueryRespose(result);
        }
        catch (Exception ex)
        {
            return _logger.Error(new UnknowError($"Не удалось получить набор тайтлов по фильтру", ex), request);
        }
    }

    private static IQueryable<Title> ApplyOrderBy(IQueryable<Title> query, GetTitlesQueryOrderBy orderBy)
    {
        return orderBy.Property switch
        {
            GetTitlesQueryOrderByProperty.Name => query.OrderBy(x => x.Name, orderBy.Direction),
            GetTitlesQueryOrderByProperty.Score => query.OrderBy(x => x.Scores, orderBy.Direction),
            GetTitlesQueryOrderByProperty.CreatedAt => query.OrderBy(x => x.CreatedAt, orderBy.Direction),
            _ => query
        };
    }

    private static IQueryable<Title> ApplyFilters(IQueryable<Title> query, GetTitlesQueryFilter? filter)
    {
        if (filter is null)
        {
            return query;
        }

        var predicate = PredicateBuilder.New<Title>();
        if (!string.IsNullOrEmpty(filter.Name))
        {
            predicate = predicate.And(x => x.Name.Contains(filter.Name));
        }

        if (filter.ScoreFrom.HasValue)
        {
            predicate = predicate.And(x => x.Score >= filter.ScoreFrom.Value);
        }

        if (filter.ScoreTo.HasValue)
        {
            predicate = predicate.And(x => x.Score <= filter.ScoreTo.Value);
        }

        if (filter.CollectionId.HasValue)
        {
            predicate = predicate.And(x => x.Collections.Any(c => c.CollectionId == filter.CollectionId.Value));
        }

        if (filter.CategoriesId?.Count > 0)
        {
            predicate = predicate.And(x => x.Categories.Any(c => filter.CategoriesId.Contains(c.CategoryId)));
        }

        if (filter.TagsId?.Count > 0)
        {
            predicate = predicate.And(x => x.Tags.Any(t => filter.TagsId.Contains(t.TagId)));
        }

        return query.Where(predicate);
    }

    private record TempTitleModel(
        Guid Id,
        string Name,
        string Description,
        decimal Score,
        string Author,
        Guid CreatedByUserId,
        DateTime CreatedAt);

    private async IAsyncEnumerable<GetTitlesQueryResponseValue> GetCategroiesAndTagsToTitles(
        ICollection<TempTitleModel> titles,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (var title in titles)
        {
            var categories = GetCategoriesForTitle(title.Id, cancellationToken);
            var tags = GetTagsForTitle(title.Id, cancellationToken);

            await Task.WhenAll(categories, tags);

            yield return new GetTitlesQueryResponseValue(
                title.Id,
                title.Name,
                title.Description,
                title.Score,
                title.Author,
                title.CreatedByUserId,
                title.CreatedAt,
                categories.Result,
                tags.Result);
        }
    }

    private async Task<ICollection<GetTitlesQueryResponseValuesEntityName>> GetCategoriesForTitle(Guid titleId, CancellationToken cancellationToken)
        => await _context.TitleCategories
            .AsNoTracking()
            .Where(c => c.TitleId == titleId)
            .Select(c => new GetTitlesQueryResponseValuesEntityName(c.Category.Id, c.Category.Name, c.Category.Description))
            .ToListAsync(cancellationToken);


    private async Task<ICollection<GetTitlesQueryResponseValuesEntityName>> GetTagsForTitle(Guid titleId, CancellationToken cancellationToken)
        => await _context.TitleTags
            .AsNoTracking()
            .Where(t => t.TitleId == titleId)
            .Select(t => new GetTitlesQueryResponseValuesEntityName(t.Tag.Id, t.Tag.Name, t.Tag.Description))
            .ToListAsync(cancellationToken);

}