using HugoJumpITAssessment.Data;
using Microsoft.EntityFrameworkCore;

namespace HugoJumpITAssessment.Extensions;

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