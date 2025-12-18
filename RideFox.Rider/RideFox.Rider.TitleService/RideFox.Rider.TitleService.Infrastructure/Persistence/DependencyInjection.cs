using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RideFox.Rider.TitleService.Domain.Interfaces;
using RideFox.Rider.TitleService.Infrastructure.Persistence.ContextConfigurations;

namespace RideFox.Rider.TitleService.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TitleServiceDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DbConnection"),
                npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(3),
                    errorCodesToAdd: null)));

        services.AddScoped<ITitleServiceDbContext, TitleServiceDbContext>();

        return services;
    }
}
