using GlobalErp.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace GlobalErp.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddErpApplication(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
