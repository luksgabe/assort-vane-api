using Assortvane.Api.Identity;
using Assortvane.Application.Contracts;
using Assortvane.Crosscutting.IoT;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Assortvane.Api.Extensions;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services, IConfiguration config)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));
            
        services.AddAssortvane(config);
        services.AddProblemDetails();
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.RespectRequiredConstructorParameters = true;
            options.JsonSerializerOptions.RespectNullableAnnotations = true;
        });
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var result = new BadRequestObjectResult(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid request",
                    Detail = context.HttpContext.Request.ContentLength == 0
                        ? "A JSON body is required."
                        : "The request contains missing or invalid values."
                });
                result.ContentTypes.Add("application/problem+json");
                return result;
            };
        });
        services.AddHttpContextAccessor();

        services.AddEndpointsApiExplorer();

        services.AddSwaggerDocumentation();

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => ConfigureBearer(options, config));
        services.AddAuthorizationBuilder().AddPolicy("Reports", policy => policy
            .RequireAuthenticatedUser().RequireAssertion(context =>
                !string.IsNullOrWhiteSpace(context.User.FindFirst("iss")?.Value) &&
                !string.IsNullOrWhiteSpace(context.User.FindFirst("sub")?.Value)));
        return services;
    }

    private static void ConfigureBearer(JwtBearerOptions options, IConfiguration config)
    {
        var issuer = config["Supabase:Issuer"]?.TrimEnd('/');
        options.MapInboundClaims = false;
        options.Authority = issuer;
        options.Audience = config["Supabase:Audience"] ?? "authenticated";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = issuer,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    }
}
