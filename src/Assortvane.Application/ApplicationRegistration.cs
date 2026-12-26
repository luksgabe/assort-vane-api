using Microsoft.Extensions.DependencyInjection;

namespace Assortvane.Application;

public static class ApplicationRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services, string? mapperLicense = null)
    {
        var assembly = typeof(ApplicationRegistration).Assembly;
        services.AddMediatR(options => options.RegisterServicesFromAssembly(assembly));
        services.AddAutoMapper(options => options.LicenseKey = mapperLicense, assembly);
        return services;
    }
}
