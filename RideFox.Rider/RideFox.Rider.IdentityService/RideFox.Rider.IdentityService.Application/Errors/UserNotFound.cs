namespace RideFox.Rider.IdentityService.Application.Errors;

public record UserNotFound : IdentityServiceError
{
    private const string InsideCode = "UserNotFound";

    public UserNotFound(Guid Id): base(InsideCode, $"Не найден пользователь по Id:{Id}")
    { }

    public UserNotFound() : base(InsideCode, "Пользователь не найден")
    { }
}
