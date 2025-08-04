using TestApi.Entities.Base;

namespace TestApi.Entities;

/// <summary>
///     Энергетическая станция
/// </summary>
public class Station : Entity<Guid>
{
	/// <summary>
	///     Название
	/// </summary>
    public string Name { get; set; } = string.Empty;
    
	/// <summary>
	///     Дата создания
	/// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
	/// <summary>
	///     Коллекция энергоблоков, принадлежащих этой станции
	/// </summary>
    public virtual ICollection<PowerUnit> PowerUnits { get; set; } = new List<PowerUnit>();
}