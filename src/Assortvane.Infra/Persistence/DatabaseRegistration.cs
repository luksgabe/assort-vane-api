using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Assortvane.Infra.Persistence;

public class DatabaseOptions
{
    public string Assortvane { get; set; } = string.Empty;
}

public static class DatabaseRegistration
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext<AssortvaneDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.Assortvane));
        services.AddScoped<IProductCatalog, ProductCatalog>();
        services.AddScoped<IAnalysisRepository, AnalysisRepository>();
        services.AddScoped<IUserDirectory, UserDirectory>();
        return services;
    }
}
