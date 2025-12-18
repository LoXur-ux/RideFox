using RideFox.Common.Mediator;

namespace RideFox.Rider.TitleService.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery(GetCategoriesQueryFilter? Filter = null) : IQuery<GetCategoriesQueryResponse>;

public record GetCategoriesQueryFilter(string Name);