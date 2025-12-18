using RideFox.Common.Mediator;

namespace RideFox.Rider.TitleService.Application.Features.Tags.Queries.GetTags;

public record GetTagsQuery(GetTagsQueryFilter? Filter) : IQuery<GetTagsQueryResponse>;

public record GetTagsQueryFilter(string Name);