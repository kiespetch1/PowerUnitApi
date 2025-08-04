using System.Net;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApi.Abstractions;
using TestApi.Extensions.Attributes;
using TestApi.Models;
using TestApi.Models.Common;
using TestApi.Services;

namespace TestApi.Controllers;

/// <summary>
///     API для работы с энергоблоками
/// </summary>
[ApiController]
[Route("api/v1/power_units")]
public class PowerUnitsController(
    IPowerUnitService powerUnitService,
    IMapper mapper) : ControllerBase
{
    /// <summary>
    ///     Получение списка энергоблоков с фильтрацией
    /// </summary>
    /// <param name="parameters">Параметры запроса и фильтрации</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список энергоблоков</returns>
    /// <response code="200">Успешное получение списка</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet]
    [ResponseStatusCodes(HttpStatusCode.OK, HttpStatusCode.InternalServerError)]
    public async Task<CollectionResult<PowerUnitModel>> GetAsync(
        [FromQuery] PowerUnitsQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var powerUnits = await powerUnitService.GetFilteredAsync(parameters, cancellationToken);
        return mapper.Map<CollectionResult<PowerUnitModel>>(powerUnits);
    }

    /// <summary>
    ///     Получение энергоблока по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор энергоблока</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Энергоблок</returns>
    /// <response code="200">Успешное получение энергоблока</response>
    /// <response code="404">Энергоблок не найден</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpGet("{id:guid}")]
    [ResponseStatusCodes(HttpStatusCode.OK, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError)]
    public async Task<PowerUnitModel> GetByIdAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var powerUnit = await powerUnitService.GetByIdAsync(id, cancellationToken);
        return mapper.Map<PowerUnitModel>(powerUnit);
    }

    /// <summary>
    ///     Создание нового энергоблока
    /// </summary>
    /// <param name="parameters">Параметры создания энергоблока</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Идентификатор созданного энергоблока</returns>
    /// <response code="201">Энергоблок успешно создан</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ResponseStatusCodes(HttpStatusCode.Created, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError)]
    public async Task<Result<Guid>> CreateAsync(
        [FromBody] CreatePowerUnitParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var id = await powerUnitService.CreateAsync(parameters, cancellationToken);
        
        return new Result<Guid>(id);
    }

    /// <summary>
    ///     Обновление энергоблока
    /// </summary>
    /// <param name="id">Идентификатор энергоблока</param>
    /// <param name="parameters">Параметры обновления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="200">Энергоблок успешно обновлен</response>
    /// <response code="400">Некорректные данные</response>
    /// <response code="404">Энергоблок не найден</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ResponseStatusCodes(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError)]
    public async Task UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdatePowerUnitParameters parameters,
        CancellationToken cancellationToken = default)
    {
        await powerUnitService.UpdateAsync(id, parameters, cancellationToken);
    }

    /// <summary>
    ///     Удаление энергоблока
    /// </summary>
    /// <param name="id">Идентификатор энергоблока</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <response code="204">Энергоблок успешно удален</response>
    /// <response code="404">Энергоблок не найден</response>
    /// <response code="500">Внутренняя ошибка сервера</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ResponseStatusCodes(HttpStatusCode.NoContent, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError)]
    public async Task DeleteAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        await powerUnitService.DeleteAsync(id, cancellationToken);
    }
}