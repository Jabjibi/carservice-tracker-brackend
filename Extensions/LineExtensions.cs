using carservice_tracker_backend.Services;

namespace carservice_tracker_backend.Extensions;

public static class LineExtensions
{
    public static IServiceCollection AddLineServices(this IServiceCollection services, IConfiguration config)
    {
        // LineAuth — ใช้ดึง profile และ token exchange
        services.AddHttpClient("LineAuth", client =>
        {
            client.BaseAddress = new Uri("https://api.line.me");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        // LineOAuth — ใช้ token exchange เช่นกัน (endpoint อยู่ที่ api.line.me ไม่ใช่ access.line.me)
        services.AddHttpClient("LineOAuth", client =>
        {
            client.BaseAddress = new Uri("https://api.line.me");
        });

        services.AddScoped<LineAuthService>();
        services.AddScoped<JwtService>();
        services.AddScoped<CarService>();
        services.AddScoped<ServiceLogService>();
        services.AddScoped<DashboardService>();

        return services;
    }
}
