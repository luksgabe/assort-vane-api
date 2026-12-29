using Microsoft.Extensions.DependencyInjection;

namespace Assortvane.Infra.Persistence;

public static class RepositoryRegistration
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IProductCatalog, ProductCatalog>();
        services.AddScoped<IAnalysisRepository, AnalysisRepository>();
        services.AddScoped<IUserDirectory, UserDirectory>();
        return services;
    }
}
