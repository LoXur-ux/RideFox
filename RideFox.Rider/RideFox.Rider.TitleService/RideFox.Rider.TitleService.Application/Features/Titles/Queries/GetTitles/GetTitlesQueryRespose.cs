namespace RideFox.Rider.TitleService.Application.Features.Titles.Queries.GetTitles;

public record GetTitlesQueryRespose(ICollection<GetTitlesQueryResponseValue> Result);

public record GetTitlesQueryResponseValue(
    Guid Id,
    string Name,
    string Description,
    decimal Score,
    string Author,
    Guid CreatedByUserId,
    DateTime CreatedAt,
    ICollection<GetTitlesQueryResponseValuesEntityName> Categories,
    ICollection<GetTitlesQueryResponseValuesEntityName> Tags);

public record GetTitlesQueryResponseValuesEntityName(Guid Id, string Name, string? Description);
