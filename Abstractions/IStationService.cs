using TestApi.Entities;
using TestApi.Models;
using TestApi.Models.Common;

namespace TestApi.Abstractions;

/// <summary>
///     Сервис для работы со станциями
/// </summary>
public interface IStationService
{
    /// <summary>
    ///     Получение отфильтрованного списка станций
    /// </summary>
    /// <param name="parameters">Параметры фильтрации</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Отфильтрованный список станций</returns>
    Task<CollectionResult<Station>> GetFilteredAsync(
        StationsQueryParameters parameters,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Получение станции по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор станции</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Станция</returns>
    Task<Station> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Создание новой станции
    /// </summary>
    /// <param name="parameters">Параметры создания</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Идентификатор созданной станции</returns>
    Task<Guid> CreateAsync(CreateStationParameters parameters, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Обновление станции
    /// </summary>
    /// <param name="id">Идентификатор станции</param>
    /// <param name="parameters">Параметры обновления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task UpdateAsync(Guid id, UpdateStationParameters parameters, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Удаление станции
    /// </summary>
    /// <param name="id">Идентификатор станции</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}