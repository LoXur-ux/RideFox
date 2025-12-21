using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RideFox.Common.Common.Domain.Interfaces;
using RideFox.Rider.IdentityService.Domain.Interfaces;
using RideFox.Rider.IdentityService.Infrastructure.Persistence.ContextConfigurations;

namespace RideFox.Rider.IdentityService.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var str = configuration.GetConnectionString("Postgres.IdentityService");
        services.AddDbContext<IIdentityServiceDbContext, IdentityServiceDbContext>(options =>
            options.UseNpgsql(
                str,
                npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(3),
                    errorCodesToAdd: null)));

        //services.AddScoped<IIdentityServiceDbContext, IdentityServiceDbContext>();
        services.AddScoped<ITransactionContext, IdentityServiceTransactionContext>();

        return services;
    }
}
