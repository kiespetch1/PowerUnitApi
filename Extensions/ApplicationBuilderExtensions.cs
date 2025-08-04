namespace TestApi.Extensions;

/// <summary>
///     Методы расширения для Ap
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    ///     Добавление обработчика исключений
    /// </summary>
    /// <param name="app">Приложение</param>
    public static void UseErrorHandler(this IApplicationBuilder app)
    {
        app.UseMiddleware<ErrorHandlerMiddleware>();
    }
}