using TestApi.Entities.Base;

namespace TestApi.Entities;

/// <summary>
///     Сущность связи между пользователем и ролью
/// </summary>
public class UserRole : Entity<Guid>
{
	/// <summary>
	///     Идентификатор пользователя
	/// </summary>
    public Guid UserId { get; set; }
    
	/// <summary>
	///     Идентификатор роли
	/// </summary>
    public Guid RoleId { get; set; }
    
	/// <summary>
	///     Дата назначения роли пользователю
	/// </summary>
    public DateTime AssignedAt { get; set; }
    
	/// <summary>
	///      Пользователь
	/// </summary>
    public virtual User User { get; set; }
    
	/// <summary>
	///      Роль
	/// </summary>
    public virtual Role Role { get; set; }
}