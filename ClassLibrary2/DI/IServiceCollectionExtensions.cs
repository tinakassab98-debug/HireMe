using HireMe.Utils.ClaimsProviders;
using Microsoft.Extensions.DependencyInjection;

namespace HireMe.Utils.DI;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddUtils(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IClaimsProvider, ClaimsProvider>();
        return services;
    }
}