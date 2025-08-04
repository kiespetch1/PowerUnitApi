using TestApi.Entities.Base;

namespace TestApi.Entities;

/// <summary>
///     Сущность роли пользователя в системе
/// </summary>
public class Role : Entity<Guid>
{
	/// <summary>
	///     Название роли (например, Admin, User)
	/// </summary>
    public string Name { get; set; } = string.Empty;
    
	/// <summary>
	///     Дата создания роли
	/// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
	/// <summary>
	///     Коллекция связей пользователей с ролями (many-to-many через UserRole)
	/// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}