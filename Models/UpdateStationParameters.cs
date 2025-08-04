namespace TestApi.Models;

/// <summary>
///     Параметры для обновления существующей станции
/// </summary>
public class UpdateStationParameters
{
	/// <summary>
	///     Новое название станции
	/// </summary>
    public string Name { get; set; } = string.Empty;
}