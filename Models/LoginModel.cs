namespace TestApi.Models;

/// <summary>
///     Модель ответа при успешной аутентификации
/// </summary>
public class LoginModel
{
	/// <summary>
	///     JWT токен доступа
	/// </summary>
    public string Token { get; set; }
    
	/// <summary>
	///     Refresh токен для обновления токена доступа
	/// </summary>
    public string RefreshToken { get; set; }
    
	/// <summary>
	///     Имя пользователя
	/// </summary>
    public string UserName { get; set; }
    
	/// <summary>
	///     Список ролей пользователя
	/// </summary>
    public List<string> Roles { get; set; }
}