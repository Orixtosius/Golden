using Microsoft.Extensions.DependencyInjection;

namespace Sales.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddSalesApplication(
        this IServiceCollection services)
    {
        services.AddScoped<SellGoldCommandHandler>();
        return services;
    }
}
