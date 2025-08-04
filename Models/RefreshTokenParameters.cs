namespace TestApi.Models;

/// <summary>
///     Параметры для обновления токена доступа
/// </summary>
public class RefreshTokenParameters
{
	/// <summary>
	///     Refresh токен для получения нового токена доступа
	/// </summary>
    public string RefreshToken { get; set; } = string.Empty;
}