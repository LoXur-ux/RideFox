namespace RideFox.Rider.TitleService.Application.Errors;

public record NotFoundError(string Name, string Value) : TitleServiceError("NotFound", $"Сущность не найдена по параметру {Name}={Value}");
