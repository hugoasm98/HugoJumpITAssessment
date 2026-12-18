using HugoZeissAssessment.Services;
using HugoZeissAssessment.Services.Interfaces;

namespace HugoZeissAssessment.Extensions;


public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}