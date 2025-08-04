namespace TestApi.Models;

/// <summary>
///     Модель энергоблока для передачи данных
/// </summary>
public class PowerUnitModel
{
	/// <summary>
	///     Уникальный идентификатор энергоблока
	/// </summary>
    public Guid Id { get; set; }
    
	/// <summary>
	///     Идентификатор станции, к которой принадлежит энергоблок
	/// </summary>
    public Guid StationId { get; set; }
    
	/// <summary>
	///     Название энергоблока
	/// </summary>
    public string Name { get; set; }
    
	/// <summary>
	///     Дата создания энергоблока
	/// </summary>
    public DateTime CreatedAt { get; set; }
    
	/// <summary>
	///     Дата следующего планового обслуживания
	/// </summary>
    public DateTime NextMaintenanceDate { get; set; }
    
	/// <summary>
	///     Количество датчиков на энергоблоке
	/// </summary>
    public int SensorsCount { get; set; }
}