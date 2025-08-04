namespace TestApi.Models;

/// <summary>
///     Параметры для аутентификации пользователя
/// </summary>
public class LoginParameters
{
	/// <summary>
	///     Электронная почта пользователя
	/// </summary>
    public string Email { get; set; }
    
	/// <summary>
	///     Пароль пользователя
	/// </summary>
    public string Password { get; set; }
}