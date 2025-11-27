using Microsoft.AspNetCore.RateLimiting;

namespace DenemeProjesiHandMade.Validations;
public static class ServiceCollectionExtensions
{
    public static void ConfigureRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Global Rate Limiting (Tüm uygulamaya uygulanır)
            options.AddFixedWindowLimiter("global", limiterOptions =>
            {
                limiterOptions.PermitLimit = 100;  // 1 dakika içinde en fazla 100 istek
                limiterOptions.Window = TimeSpan.FromMinutes(1);
            });

            // Login işlemi için özel Rate Limiting
            options.AddFixedWindowLimiter("login", limiterOptions =>
            {
                limiterOptions.PermitLimit = 5;  // 1 dakika içinde en fazla 5 yanlış giriş
                limiterOptions.Window = TimeSpan.FromMinutes(1);
            });
        });
    }
}
