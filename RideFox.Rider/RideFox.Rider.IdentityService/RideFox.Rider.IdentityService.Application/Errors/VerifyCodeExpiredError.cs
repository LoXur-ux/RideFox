namespace RideFox.Rider.IdentityService.Application.Errors;

public record VerifyCodeExpiredError() : IdentityServiceError("VerifyCodeExpiredError", "Срок действия кода подтверждения вышел");
