namespace TestApi.Models;

/// <summary>
///     Параметры для создания нового энергоблока
/// </summary>
public class CreatePowerUnitParameters
{
	/// <summary>
	///     Идентификатор станции
	/// </summary>
    public Guid StationId { get; set; }
    
	/// <summary>
	///     Название
	/// </summary>
    public string Name { get; set; } = string.Empty;
    
	/// <summary>
	///     Дата следующего планового обслуживания
	/// </summary>
    public DateTime NextMaintenanceDate { get; set; }
    
	/// <summary>
	///     Количество датчиков на энергоблоке
	/// </summary>
    public int SensorsCount { get; set; }
}