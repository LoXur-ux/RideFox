namespace RideFox.Rider.IdentityService.Application.Errors;

public record InvalidVerifyCodeError() : IdentityServiceError("InvalidVerifyCode", "Неверный код подтверждения");
