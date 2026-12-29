using Assortvane.Api.Common;
using Assortvane.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Assortvane.Api.Extensions;

public static class DatabaseExtension
{
    public static string BuildConnectionString(IConfiguration configuration,
        out List<string> warnings, out string source)
    {
        var raw = configuration["SUPABASE_POOLER_CONNECTION_STRING"];
        source = "env:SUPABASE_POOLER_CONNECTION_STRING";
        if (string.IsNullOrWhiteSpace(raw))
        {
            raw = configuration.GetConnectionString("DefaultConnection");
            source = "config:ConnectionStrings:DefaultConnection";
        }

        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidOperationException(
                "Set SUPABASE_POOLER_CONNECTION_STRING or ConnectionStrings:DefaultConnection.");

        var builder = new NpgsqlConnectionStringBuilder(raw);
        warnings = GetConnectionWarnings(configuration, builder);

        if (builder.Host?.EndsWith(".supabase.co", StringComparison.OrdinalIgnoreCase) == true ||
            builder.Host?.EndsWith(".pooler.supabase.com", StringComparison.OrdinalIgnoreCase) == true)
        {
            if (builder.SslMode is SslMode.Disable or SslMode.Allow or SslMode.Prefer)
                builder.SslMode = SslMode.Require;
        }

        builder.MaxAutoPrepare = 0;
        builder.Pooling = true;
        builder.Timeout = 15;
        builder.CommandTimeout = 30;
        builder.KeepAlive = 30;
        return builder.ConnectionString;
    }

    private static List<string> GetConnectionWarnings(IConfiguration configuration,
        NpgsqlConnectionStringBuilder builder)
    {
        var warnings = new List<string>();
        var expectedHost = configuration["SUPABASE_EXPECT_POOLER_HOST"];
        if (!string.IsNullOrWhiteSpace(expectedHost) &&
            !string.Equals(builder.Host, expectedHost, StringComparison.OrdinalIgnoreCase))
            warnings.Add("Database host differs from SUPABASE_EXPECT_POOLER_HOST.");

        if (int.TryParse(configuration["SUPABASE_EXPECT_POOLER_PORT"], out var port) && builder.Port != port)
            warnings.Add("Database port differs from SUPABASE_EXPECT_POOLER_PORT.");

        if (builder.Host?.EndsWith(".pooler.supabase.com", StringComparison.OrdinalIgnoreCase) == true &&
            builder.Username?.Contains('.') != true)
            warnings.Add("The Supabase pooler username should include the project reference.");

        return warnings;
    }

    public static string GetSafeConnectionTarget(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        return $"Host={builder.Host};Port={builder.Port}";
    }

    public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services,
        string connectionString, IHostEnvironment environment)
    {
        services.AddSingleton<DatabaseConnectionLoggingInterceptor>();
        services.AddDbContext<AssortvaneDbContext>((provider, options) =>
        {
            options.UseNpgsql(connectionString, postgres =>
            {
                postgres.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
                postgres.CommandTimeout(60);
            })
            .AddInterceptors(provider.GetRequiredService<DatabaseConnectionLoggingInterceptor>())
            .EnableDetailedErrors(environment.IsDevelopment() || environment.IsStaging());
        });
        return services;
    }
}
