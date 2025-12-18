using RideFox.Common.Feature;

namespace RideFox.Rider.TitleService.Application.Errors;

public record UnknowError(string Message, Exception Exception) : TitleServiceError("UnknowError", Message, Exception);