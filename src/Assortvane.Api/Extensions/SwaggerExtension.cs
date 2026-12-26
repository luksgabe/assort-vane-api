using Microsoft.OpenApi;

namespace Assortvane.Api.Extensions;

public static class SwaggerExtension
{
    public static void AddSwaggerDocumentation(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Assortvane API", Version = "v1" });

            const string bearer = "Bearer";
            c.AddSecurityDefinition(bearer, new OpenApiSecurityScheme
            {
                Description = "Enter your JWT access token.",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(bearer, document)] = []
            });
        });
    }

    public static void UseSwaggerSetup(this IApplicationBuilder app)
    {
        if (app == null) throw new ArgumentNullException(nameof(app));

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        });
    }
}
