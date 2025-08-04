using TestApi.Extensions;

namespace TestApi;

/// <summary />
public static class Program
{
    /// <summary />
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        await host.MigrateDatabaseAsync();
        await host.SeedDataAsync();

        await host.RunAsync();
    }

    /// <summary />
    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            });
    }
}