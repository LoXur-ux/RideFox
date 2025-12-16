using Grpc.Core;
using Grpc.Core.Interceptors;

namespace RideFox.Rider.IdentityService.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddGrpcServices(this IServiceCollection services)
    {
        //services.AddGrpc(options =>
        //{
        //    options.Interceptors.Add<Interceptor>();
        //});

        return services;
    }

    public static WebApplication MapGrpcServices(this WebApplication app)
    {
        //app.MapGrpcService<GrpcService>();

        return app;
    }
}