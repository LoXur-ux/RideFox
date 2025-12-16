namespace RideFox.Rider.IdentityService.Application.Errors;

public record UnknownError(string Message, Exception? Exception = null)
    : IdentityServiceError("UnknownError", $"Произошла неизвестная ошибка: {Message}", Exception);