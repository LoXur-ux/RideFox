namespace RideFox.Rider.TitleService.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQueryResponse(ICollection<GetCategoriesQueryResponseValue> Result);

public record GetCategoriesQueryResponseValue(Guid Id, string Name, string Description);
