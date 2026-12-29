using Assortvane.Crosscutting.Commons;
using Microsoft.IdentityModel.Tokens;

namespace Assortvane.Api.Extensions;

public static class JwtExtension
{
    public static IServiceCollection AddJwtConfiguration(this IServiceCollection services, IConfiguration configuration, string appJwtSettingsKey = null)
    {
        if (services == null)
        {
            throw new ArgumentException("services");
        }

        if (configuration == null)
        {
            throw new ArgumentException("configuration");
        }

        IConfigurationSection section = configuration.GetSection(appJwtSettingsKey ?? "AppJwtSettings");
        services.Configure<AppJwtSettings>(section);
        AppJwtSettings appSettings = section.Get<AppJwtSettings>()!;
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "Bearer";
            options.DefaultChallengeScheme = "Bearer";
        })
        .AddJwtBearer(options =>
        {
            options.Authority = appSettings.Authority;
            options.Audience = appSettings.Audience;
            options.MapInboundClaims = false;
            options.RequireHttpsMetadata = true;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = appSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = appSettings.Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
            };
        });

        return services;
    }
}

