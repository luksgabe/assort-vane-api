using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Assortvane.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Assortvane.Api.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    internal const string DatabaseVariable = "ASSORTVANE_TEST_DATABASE";

    private const string Issuer = "https://assortvane.test/auth";
    private const string Audience = "authenticated";
    private readonly SymmetricSecurityKey signingKey = new(RandomNumberGenerator.GetBytes(32));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var database = Environment.GetEnvironmentVariable(DatabaseVariable);
        var seedDemo = !string.IsNullOrWhiteSpace(database);
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = database ?? "Host=localhost;Database=assortvane_tests",
                ["Demo:SeedAmazon"] = seedDemo.ToString(),
                ["AppJwtSettings:Authority"] = Issuer,
                ["AppJwtSettings:Issuer"] = Issuer,
                ["AppJwtSettings:Audience"] = Audience
            }));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AssortvaneDbContext>>();
            services.AddDbContext<AssortvaneDbContext>(options => options.UseNpgsql(database));
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = null;
                options.MetadataAddress = string.Empty;
                options.ConfigurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(
                    new OpenIdConnectConfiguration { Issuer = Issuer });
                options.TokenValidationParameters.ValidIssuer = Issuer;
                options.TokenValidationParameters.ValidAudience = Audience;
                options.TokenValidationParameters.IssuerSigningKey = signingKey;
            });
        });
    }

    internal HttpClient CreateHttpsClient() => CreateClient(new()
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    internal HttpClient CreateAuthenticatedClient()
    {
        var client = CreateHttpsClient();
        var token = new JwtSecurityToken(
            Issuer,
            Audience,
            [new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString())],
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        return client;
    }
}

public class TestDatabaseFactAttribute : FactAttribute
{
    public TestDatabaseFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(ApiFactory.DatabaseVariable)))
            Skip = $"Set {ApiFactory.DatabaseVariable} to a migrated PostgreSQL test database.";
    }
}
