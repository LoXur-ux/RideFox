namespace RideFox.Rider.IdentityService.Application.Features.Users.Requests.GetProfileInfo;

public record GetProfileInfoRequestResponse(Guid Id, string Login, string Email, DateTime? BirthDate, string? AvatarUrl, ICollection<GetProfileInfoRequestResponseRole> Roles);

public record GetProfileInfoRequestResponseRole(Guid Id, string RoleName);
