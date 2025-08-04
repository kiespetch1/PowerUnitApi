using TestApi.Entities;
using TestApi.Models;
using TestApi.Models.Common;

namespace TestApi.Abstractions;

/// <summary>
///     Сервис для работы с энергоблоками
/// </summary>
public interface IPowerUnitService
{
    /// <summary>
    ///     Получение отфильтрованного списка энергоблоков
    /// </summary>
    /// <param name="parameters">Параметры фильтрации</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Отфильтрованный список энергоблоков</returns>
    Task<CollectionResult<PowerUnit>> GetFilteredAsync(
        PowerUnitsQueryParameters parameters,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Получение энергоблока по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор энергоблока</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Энергоблок</returns>
    Task<PowerUnit> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Создание нового энергоблока
    /// </summary>
    /// <param name="parameters">Параметры создания</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Идентификатор созданного энергоблока</returns>
    Task<Guid> CreateAsync(CreatePowerUnitParameters parameters, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Обновление энергоблока
    /// </summary>
    /// <param name="id">Идентификатор энергоблока</param>
    /// <param name="parameters">Параметры обновления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task UpdateAsync(Guid id, UpdatePowerUnitParameters parameters, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Удаление энергоблока
    /// </summary>
    /// <param name="id">Идентификатор энергоблока</param>
    /// <param name="cancellationToken">Токен отмены</param>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}