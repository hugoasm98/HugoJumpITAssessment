using HugoJumpITAssessment.Services;
using HugoJumpITAssessment.Services.Interfaces;

namespace HugoJumpITAssessment.Extensions;


public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}