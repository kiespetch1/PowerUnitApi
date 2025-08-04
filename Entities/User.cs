using TestApi.Entities.Base;

namespace TestApi.Entities;

/// <summary>
///      Пользователь
/// </summary>
public class User : Entity<Guid>
{
	/// <summary>
	///     Полное имя
	/// </summary>
    public string FullName { get; set; } = string.Empty;
    
	/// <summary>
	///     Электронная почта
	/// </summary>
    public string Email { get; set; } = string.Empty;
    
	/// <summary>
	///     Хеш пароля
	/// </summary>
    public string PasswordHash { get; set; } = string.Empty;
    
	/// <summary>
	///     Дата создания
	/// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
	/// <summary>
	///     Коллекция ролей
	/// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}