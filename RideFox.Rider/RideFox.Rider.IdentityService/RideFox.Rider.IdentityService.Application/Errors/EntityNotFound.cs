namespace RideFox.Rider.IdentityService.Application.Errors;

public record EntityNotFound(string EntityName, string ParamName, string ParamValue)
    : IdentityServiceError("EntityNotFound", $"Сущность {EntityName} не найдена с параметром {ParamName}:{ParamValue}");
