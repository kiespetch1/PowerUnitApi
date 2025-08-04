using System.Reflection;
using TestApi.Data;
using TestApi.Extensions;
using TestApi.Settings;

namespace TestApi;

public class Startup(IConfiguration configuration)
{
    private readonly ApiDocumentationSettings _apiDocsSettings = configuration.GetSectionAs<ApiDocumentationSettings>();

    /// <summary />
    public void ConfigureServices(IServiceCollection services)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDatabase<DatabaseContext>(connectionString!);
        services.AddDataSeeder<DataSeeder, DatabaseContext>();

        services.AddControllersWithSnakeCase();
        services.AddRouting(options => options.LowercaseUrls = true);
        services.AddEndpointsApiExplorer();
        services.AddApiDocumentation(_apiDocsSettings);
        services.AddCors(EnvironmentUtils.DefaultId.ToString());

        var authSettings = configuration.GetSectionAs<JwtTokenSettings>();
        services.AddAuthConfiguration(authSettings);
        
        services.AddDomainServices();
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
    }

    /// <summary />
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseErrorHandler();

        app.UseApiDocumentation(_apiDocsSettings);

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(EnvironmentUtils.DefaultId.ToString());

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGet("/internal/health", _ => Task.CompletedTask);
            endpoints.MapApiDocumentation(_apiDocsSettings);
        });
    }
}