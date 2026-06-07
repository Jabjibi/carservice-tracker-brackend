using carservice_tracker_backend.Services;

namespace carservice_tracker_backend.Extensions;

public static class LineExtensions
{
    public static IServiceCollection AddLineServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpClient("LineAuth", client =>
        {
            client.BaseAddress = new Uri("https://api.line.me");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        services.AddHttpClient("LineOAuth", client =>
        {
            client.BaseAddress = new Uri("https://access.line.me");
        });

        services.AddScoped<LineAuthService>();
        services.AddScoped<JwtService>();
        services.AddScoped<CarService>();
        services.AddScoped<ServiceLogService>();
        services.AddScoped<DashboardService>();

        return services;
    }
}
