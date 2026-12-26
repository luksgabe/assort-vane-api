using Assortvane.Api.Configurations;
using Assortvane.Api.Extensions;
using Assortvane.Api.Middleware;
using Assortvane.Crosscutting.IoT;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", true, true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables();


builder.Services.AddDependencyInjection(builder.Configuration);
builder.Services.AddApiCors(builder.Configuration);



var app = builder.Build();
if (app.Configuration.GetValue<bool>("Demo:SeedAmazon"))
    await app.Services.SeedDemoAsync();

app.UseExceptionHandler();
app.UseHttpsRedirection();


app.UseApiCors();

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<RequestValidationMiddleware>();
app.MapControllers();
app.Run();

public partial class Program { }
