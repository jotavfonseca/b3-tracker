using B3Tracker.Application.Assets;
using B3Tracker.Application.Trades;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace B3Tracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<CreateAssetHandler>();
        services.AddScoped<ListAssetsHandler>();
        services.AddScoped<GetAssetHandler>();
        services.AddScoped<RegisterTradeHandler>();
        services.AddScoped<ListTradesHandler>();
        services.AddScoped<RemoveTradeHandler>();
        return services;
    }
}
