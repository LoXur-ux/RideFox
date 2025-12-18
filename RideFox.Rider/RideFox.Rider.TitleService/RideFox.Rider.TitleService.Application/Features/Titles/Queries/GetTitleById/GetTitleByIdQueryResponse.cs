namespace RideFox.Rider.TitleService.Application.Features.Titles.Queries.GetTitleById;

public record GetTitleByIdQueryResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Score,
    string Author,
    Guid CreatedByUserId,
    DateTime CreatedAt,
    ICollection<GetTitleByIdQueryResponseValuesEntityName> Categories,
    ICollection<GetTitleByIdQueryResponseValuesEntityName> Tags);

public record GetTitleByIdQueryResponseValuesEntityName(Guid Id, string Name, string Desciption);
