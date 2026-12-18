using HugoZeissAssessment.Data;
using Microsoft.EntityFrameworkCore;

namespace HugoZeissAssessment.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("db")
            ));

        return services;
    }
}