using Microsoft.Extensions.DependencyInjection;
using Sales.Application.Selling;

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
