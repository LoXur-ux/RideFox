using RideFox.Common.Enums;
using RideFox.Common.Mediator;

namespace RideFox.Rider.TitleService.Application.Features.Titles.Queries.GetTitles;

public record GetTitlesQuery(
    int Page,
    int PageSize,
    Guid UserId,
    Guid TypeId,
    GetTitlesQueryOrderBy OrderBy,
    GetTitlesQueryFilter? Filter)
    : IQuery<GetTitlesQueryRespose>;

public record GetTitlesQueryOrderBy(
    GetTitlesQueryOrderByProperty Property,
    OrderDirection Direction);

public enum GetTitlesQueryOrderByProperty
{
    Name,
    Score,
    CreatedAt
}

public record GetTitlesQueryFilter(
    string? Name,
    decimal? ScoreFrom,
    decimal? ScoreTo,
    Guid? CollectionId,
    ICollection<Guid>? CategoriesId,
    ICollection<Guid>? TagsId);
