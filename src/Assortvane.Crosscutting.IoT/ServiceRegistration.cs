using Assortvane.Application;
using Assortvane.Infra.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Assortvane.Crosscutting.IoT;

public static class ServiceRegistration
{
    public static IServiceCollection AddAssortvane(this IServiceCollection services, IConfiguration config)
    {

        services.AddOptions<DatabaseOptions>().Bind(config.GetSection("ConnectionStrings"))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Assortvane), "Configure ConnectionStrings:Assortvane.");
        return services.AddApplication(config["AutoMapper:LicenseKey"]).AddDatabase();
    }
}
