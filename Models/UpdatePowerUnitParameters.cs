namespace TestApi.Models;

/// <summary>
///     Параметры для обновления существующего энергоблока
/// </summary>
public class UpdatePowerUnitParameters
{
	/// <summary>
	///     Новое название
	/// </summary>
    public string Name { get; set; } = string.Empty;
    
	/// <summary>
	///     Новая дата следующего планового обслуживания
	/// </summary>
    public DateTime NextMaintenanceDate { get; set; }
    
	/// <summary>
	///     Новое количество датчиков на энергоблоке
	/// </summary>
    public int SensorsCount { get; set; }
}