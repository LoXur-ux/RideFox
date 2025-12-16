using Mapster;
using RideFox.Rider.IdentityService.Domain.Entities;

namespace RideFox.Rider.IdentityService.Application.Features.Users.Requests.GetProfileInfo;

internal class AdapterConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, GetProfileInfoRequestResponse>()
            .Map(dest => dest.Roles, src => src.Roles.Select(x => new GetProfileInfoRequestResponseRole(x.RoleId, x.Role.Name)));
    }
}
