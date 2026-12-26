using Assortvane.Infra.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Assortvane.Crosscutting.IoT;

public static class DemoRegistration
{
    public static async Task SeedDemoAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await AmazonDemo.SeedAsync(scope.ServiceProvider.GetRequiredService<AssortvaneDbContext>());
    }
}
