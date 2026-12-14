using B3Tracker.Application.Assets;
using Microsoft.Extensions.DependencyInjection;

namespace B3Tracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateAssetHandler>();
        services.AddScoped<ListAssetsHandler>();
        services.AddScoped<GetAssetHandler>();
        return services;
    }
}
