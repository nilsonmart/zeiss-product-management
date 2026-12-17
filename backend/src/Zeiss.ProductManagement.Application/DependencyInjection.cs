using Microsoft.Extensions.DependencyInjection;
using Zeiss.ProductManagement.Application.Interfaces.Services;
using Zeiss.ProductManagement.Application.Services;

namespace Zeiss.ProductManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
