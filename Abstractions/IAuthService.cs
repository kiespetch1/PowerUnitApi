using TestApi.Models;

namespace TestApi.Abstractions;

/// <summary>
///		Интерфейс сервиса аутентификации
/// </summary>
public interface IAuthService
{
	/// <summary>
	///     Выполняет аутентификацию пользователя по email и паролю
	/// </summary>
	/// <param name="parameters">Параметры для входа (email и пароль)</param>
	/// <returns>Модель входа с токенами и информацией о пользователе или null при неудачной аутентификации</returns>
    Task<LoginModel?> LoginAsync(LoginParameters parameters);
    
	/// <summary>
	///     Обновляет токен доступа с помощью refresh токена
	/// </summary>
	/// <param name="parameters">Параметры с refresh токеном</param>
	/// <returns>Новая модель входа с обновленными токенами или null при недействительном refresh токене</returns>
    Task<LoginModel?> RefreshTokenAsync(RefreshTokenParameters parameters);
    
	/// <summary>
	///     Проверяет действительность JWT токена
	/// </summary>
	/// <param name="token">JWT токен для проверки</param>
	/// <returns>True если токен действителен, иначе false</returns>
    Task<bool> ValidateTokenAsync(string token);
}