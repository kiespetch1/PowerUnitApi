namespace TestApi.Models;

/// <summary>
///     Модель станции
/// </summary>
public class StationModel
{
	/// <summary>
	///     Идентификатор
	/// </summary>
    public Guid Id { get; set; }
    
	/// <summary>
	///     Название
	/// </summary>
    public string Name { get; set; } = string.Empty;
    
	/// <summary>
	///     Дата создания
	/// </summary>
    public DateTime CreatedAt { get; set; }
    
	/// <summary>
	///     Список энергоблоков, принадлежащих станции
	/// </summary>
    public List<PowerUnitModel> PowerUnits { get; set; } = new List<PowerUnitModel>();
}
