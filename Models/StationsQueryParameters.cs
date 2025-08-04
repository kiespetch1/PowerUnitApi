using TestApi.Common;
using TestApi.Common.Enums;

namespace TestApi.Models;

/// <summary>
///     Параметры запроса для получения списка станций
/// </summary>
public class StationsQueryParameters : QueryParameters
{
    /// <summary>
    ///     Идентификаторы станций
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
    ///     Фильтр по наличию энергоблоков
    /// </summary>
    public bool? HasPowerUnits { get; set; }

    /// <summary>
    ///     Минимальное количество энергоблоков на станции
    /// </summary>
    public int? MinPowerUnitsCount { get; set; }

    /// <summary>
    ///     Максимальное количество энергоблоков на станции
    /// </summary>
    public int? MaxPowerUnitsCount { get; set; }

    /// <inheritdoc />
    public override SortOrder? SortOrder { get; set; } = TestApi.Common.Enums.SortOrder.Descending;

    /// <inheritdoc />
    public override string? SortBy { get; set; } = "createdAt";
}