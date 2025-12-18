using RideFox.Common.Feature;

namespace RideFox.Rider.TitleService.Application.Errors;

public record TitleServiceError(string Code, string Message, Exception? Exception = null)
    : Error("RideFox.Rider.TitleService", Code, Message, Exception);
