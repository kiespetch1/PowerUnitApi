namespace TestApi.Abstractions;

/// <summary>
///     Интерфейс для инициализации данных
/// </summary>
public interface IDataSeeder
{
    /// <summary>
    ///     Инициализация данных в базе данных
    /// </summary>
    Task SeedAsync();
}