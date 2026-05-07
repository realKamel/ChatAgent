using ChatAgent.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ChatAgent.WebApplicationHelpers;

public static class DependencyInjection
{
    public static void AddWebAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllersWithViews();
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("Default"));
        });
    }
}
