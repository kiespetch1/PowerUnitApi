using TestApi.Common;
using TestApi.Common.Enums;

namespace TestApi.Models;

/// <summary>
///     Параметры запроса для получения списка энергоблоков
/// </summary>
public class PowerUnitsQueryParameters : QueryParameters
{
    /// <summary>
    ///     Идентификаторы энергоблоков
    /// </summary>
    public List<Guid>? PowerUnitIds { get; set; }

    /// <summary>
    ///     Идентификаторы станций для фильтрации
    /// </summary>
    public List<Guid>? StationIds { get; set; }

    /// <summary>
    ///     Фильтр по дате создания (от)
    /// </summary>
    public DateTime? CreatedFrom { get; set; }

    /// <summary>
    ///     Фильтр по дате создания (до)
    /// </summary>
    public DateTime? CreatedTo { get; set; }

    /// <summary>
    ///     Фильтр по дате планового обслуживания (от)
    /// </summary>
    public DateTime? MaintenanceFrom { get; set; }

    /// <summary>
    ///     Фильтр по дате планового обслуживания (до)
    /// </summary>
    public DateTime? MaintenanceTo { get; set; }

    /// <summary>
    ///     Минимальное количество датчиков
    /// </summary>
    public int? MinSensorsCount { get; set; }

    /// <summary>
    ///     Максимальное количество датчиков
    /// </summary>
    public int? MaxSensorsCount { get; set; }

    /// <inheritdoc />
    public override SortOrder? SortOrder { get; set; } = TestApi.Common.Enums.SortOrder.Descending;

    /// <inheritdoc />
    public override string? SortBy { get; set; } = "createdAt";
}