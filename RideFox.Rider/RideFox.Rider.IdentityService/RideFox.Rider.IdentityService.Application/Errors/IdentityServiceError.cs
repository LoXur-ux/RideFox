using RideFox.Common.Common.Feature;

namespace RideFox.Rider.IdentityService.Application.Errors;

public record IdentityServiceError : Error
{
    public IdentityServiceError(string Code, string Message, Exception? Exception = null) : base("RideFox.Rider.IdentityService", Code, Message, Exception)
    { }
}