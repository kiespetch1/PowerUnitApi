using TestApi.Entities.Base;

namespace TestApi.Entities;

/// <summary>
///     Сущность энергоблока станции
/// </summary>
public class PowerUnit : Entity<Guid>
{
	/// <summary>
	///     Идентификатор станции, к которой принадлежит энергоблок
	/// </summary>
    public Guid StationId { get; set; }
    
	/// <summary>
	///     Название энергоблока
	/// </summary>
    public string Name { get; set; } = string.Empty;
    
	/// <summary>
	///     Дата создания записи об энергоблоке
	/// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
	/// <summary>
	///     Дата следующего планового технического обслуживания
	/// </summary>
    public DateTime NextMaintenanceDate { get; set; }
    
	/// <summary>
	///     Количество датчиков, установленных на энергоблоке
	/// </summary>
    public int SensorsCount { get; set; }
    
	/// <summary>
	///     Навигационное свойство для станции, к которой принадлежит энергоблок
	/// </summary>
    public virtual Station Station { get; set; } = null!;
}