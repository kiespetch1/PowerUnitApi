using TestApi.Abstractions;
using TestApi.Services;

namespace TestApi.Extensions;

/// <summary>
///     Методы расширения для DI
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Добавление CORS в DI
    /// </summary>
    /// <param name="corsPolicyName">Название политики CORS</param>
    /// <param name="services">Коллекция сервисов</param>
    /// <returns>Обновленная коллекция сервисов</returns>
    public static IServiceCollection AddCors(this IServiceCollection services, string corsPolicyName)
    {
        services.AddCors(options => options.AddPolicy(corsPolicyName, builder =>
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyMethod();
            builder.AllowAnyHeader();
        }));

        return services;
    }

	/// <summary>
	///     Регистрация бизнес-сервисов в DI
	/// </summary>
	/// <param name="services">Коллекция сервисов</param>
	/// <returns>Обновленная коллекция сервисов</returns>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IStationService, StationService>();
        services.AddScoped<IPowerUnitService, PowerUnitService>();
        services.AddScoped<IAuthService, AuthService>();
        
        return services;
    }
}