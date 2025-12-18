namespace RideFox.Rider.TitleService.Application.Features.Tags.Queries.GetTags;

public record GetTagsQueryResponse(ICollection<GetTagsQueryResponseValue> Result);

public record GetTagsQueryResponseValue(Guid Id, string Name, string Description);
