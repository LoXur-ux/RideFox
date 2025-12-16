namespace RideFox.Rider.IdentityService.Infrastructure.Services.Notifications;

public interface INotificationService
{
    Task SendVerificationCodeAsync(string email, string code);
}
