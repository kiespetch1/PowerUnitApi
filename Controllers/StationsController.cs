using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi.Abstractions;
using TestApi.Extensions.Attributes;
using TestApi.Models;
using TestApi.Models.Common;

namespace TestApi.Controllers;

/// <summary>
///     API для работы со станциями
/// </summary>
[ApiController]
[Route("api/v1/stations")]
public class StationsController(
    IStationService stationService,
    IMapper mapper) : ControllerBase
{
    /// <summary>
    ///     Получение списка станций с фильтрацией
    /// </summary>
    /// <param name="parameters">Параметры запроса и фильтрации</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список станций</returns>
    /// <response code="200">Успешное получение списка</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet]
    [ResponseStatusCodes(HttpStatusCode.OK, HttpStatusCode.InternalServerError)]
    public async Task<CollectionResult<StationModel>> GetAsync(
        [FromQuery] StationsQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var stations = await stationService.GetFilteredAsync(parameters, cancellationToken);
        return mapper.Map<CollectionResult<StationModel>>(stations);
    }

    /// <summary>
    ///     Получение станции по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор станции</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Станция</returns>
    /// <response code="200">Успешное получение станции</response>
    /// <response code="404">Станция не найдена</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("{id:guid}")]
    [ResponseStatusCodes(HttpStatusCode.OK, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError)]
    public async Task<StationModel> GetByIdAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var station = await stationService.GetByIdAsync(id, cancellationToken);
        return mapper.Map<StationModel>(station);
    }

    /// <summary>
    ///     Создание новой станции
    /// </summary>
    /// <param name="parameters">Параметры создания станции</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Идентификатор созданной станции</returns>
    /// <response code="201">Станция успешно создана</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ResponseStatusCodes(HttpStatusCode.Created, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError)]
    public async Task<Result<Guid>> CreateAsync(
        [FromBody] CreateStationParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var id = await stationService.CreateAsync(parameters, cancellationToken);
        
        return new Result<Guid>(id);
    }

    /// <summary>
    ///     Обновление станции
    /// </summary>
    /// <param name="id">Идентификатор станции</param>
    /// <param name="parameters">Параметры обновления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Станция успешно обновлена</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="404">Станция не найдена</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ResponseStatusCodes(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError)]
    public async Task UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateStationParameters parameters,
        CancellationToken cancellationToken = default)
    {
        await stationService.UpdateAsync(id, parameters, cancellationToken);
    }

    /// <summary>
    ///     Удаление станции
    /// </summary>
    /// <param name="id">Идентификатор станции</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="204">Станция успешно удалена</response>
    /// <response code="404">Станция не найдена</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ResponseStatusCodes(HttpStatusCode.NoContent, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError)]
    public async Task DeleteAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        await stationService.DeleteAsync(id, cancellationToken);
    }
}