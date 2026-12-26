namespace Assortvane.Api.Configurations;

public static class CorsExtensions
{
    public static IServiceCollection AddApiCors(this IServiceCollection services, IConfiguration config) =>
        services.AddCors(options =>
        {
            foreach (var name in new[] { "Development", "Production" })
            {
                var origins = config.GetSection($"Cors:{name}").Get<string[]>() ?? [];
                options.AddPolicy(name, policy => policy.WithOrigins(origins)
                    .WithMethods("GET", "POST").WithHeaders("Authorization", "Content-Type"));
            }
        });

    public static void UseApiCors(this WebApplication app) =>
        app.UseCors(app.Environment.IsDevelopment() ? "Development" : "Production");
}
