using CpfLookup.Application.Interfaces;
using CpfLookup.Application.Services;
using CpfLookup.Domain.Interfaces;
using CpfLookup.Infrastructure.ExternalApi;
using Microsoft.Extensions.DependencyInjection;

namespace CpfLookup.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<IGovApiClient, GovApiClient>();
        
        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICpfLookupService, CpfLookupService>();
        
        return services;
    }
}
