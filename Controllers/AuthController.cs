using Microsoft.AspNetCore.Mvc;
using TestApi.Abstractions;
using TestApi.Models;
using TestApi.Services;

namespace TestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
	/// <summary>
	///     Аутентификация пользователя
	/// </summary>
	/// <param name="parameters">Параметры для входа (email и пароль)</param>
	/// <returns>JWT токен и информацию о пользователе при успешной аутентификации</returns>
	/// <response code="200">Успешная аутентификация</response>
	/// <response code="400">Некорректные данные запроса</response>
	/// <response code="401">Неверные учетные данные</response>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginParameters parameters)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await authService.LoginAsync(parameters);
        
        if (result == null)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        return Ok(result);
    }

	/// <summary>
	///     Обновление токена доступа с помощью refresh токена
	/// </summary>
	/// <param name="parameters">Refresh токен для получения нового токена доступа</param>
	/// <returns>Новый JWT токен и refresh токен</returns>
	/// <response code="200">Токен успешно обновлен</response>
	/// <response code="400">Некорректные данные запроса</response>
	/// <response code="401">Недействительный refresh токен</response>
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenParameters parameters)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await authService.RefreshTokenAsync(parameters);
        
        if (result == null)
        {
            return Unauthorized(new { message = "Invalid refresh token" });
        }

        return Ok(result);
    }
}