using Microsoft.EntityFrameworkCore;
using TestApi.Abstractions;
using TestApi.Data;
using TestApi.Entities;
using TestApi.Extensions;
using TestApi.Models;
using TestApi.Models.Common;

namespace TestApi.Services;

/// <summary>
///     Сервис для работы с энергоблоками
/// </summary>
public class PowerUnitService(DatabaseContext context) : IPowerUnitService
{
    /// <inheritdoc />
    public async Task<CollectionResult<PowerUnit>> GetFilteredAsync(
        PowerUnitsQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var query = context.PowerUnits.AsQueryable();

        if (parameters.PowerUnitIds != null && parameters.PowerUnitIds.Count > 0)
        {
            query = query.Where(x => parameters.PowerUnitIds.Contains(x.Id));
        }

        if (parameters.StationIds != null && parameters.StationIds.Count > 0)
        {
            query = query.Where(x => parameters.StationIds.Contains(x.StationId));
        }

        if (!string.IsNullOrEmpty(parameters.Search))
        {
            query = query.Where(x => x.Name.Contains(parameters.Search));
        }

        if (parameters.CreatedFrom.HasValue)
        {
            query = query.Where(x => x.CreatedAt >= parameters.CreatedFrom.Value);
        }

        if (parameters.CreatedTo.HasValue)
        {
            query = query.Where(x => x.CreatedAt <= parameters.CreatedTo.Value);
        }

        if (parameters.MaintenanceFrom.HasValue)
        {
            query = query.Where(x => x.NextMaintenanceDate >= parameters.MaintenanceFrom.Value);
        }

        if (parameters.MaintenanceTo.HasValue)
        {
            query = query.Where(x => x.NextMaintenanceDate <= parameters.MaintenanceTo.Value);
        }

        if (parameters.MinSensorsCount.HasValue)
        {
            query = query.Where(x => x.SensorsCount >= parameters.MinSensorsCount.Value);
        }

        if (parameters.MaxSensorsCount.HasValue)
        {
            query = query.Where(x => x.SensorsCount <= parameters.MaxSensorsCount.Value);
        }

        // Include связанных данных
        query = query.Include(x => x.Station);

        return await query.ToCollectionResultAsync(parameters, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PowerUnit> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.PowerUnits
            .Include(x => x.Station)
            .SingleOrNotFoundAsync(id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Guid> CreateAsync(CreatePowerUnitParameters parameters, CancellationToken cancellationToken = default)
    {
        await context.Stations.SingleOrNotFoundAsync(parameters.StationId, cancellationToken);

        var powerUnit = new PowerUnit
        {
            StationId = parameters.StationId,
            Name = parameters.Name,
            NextMaintenanceDate = parameters.NextMaintenanceDate,
            SensorsCount = parameters.SensorsCount,
            CreatedAt = DateTime.UtcNow
        };

        context.PowerUnits.Add(powerUnit);
        await context.SaveChangesAsync(cancellationToken);

        return powerUnit.Id;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Guid id, UpdatePowerUnitParameters parameters, CancellationToken cancellationToken = default)
    {
        var powerUnit = await context.PowerUnits
            .SingleOrNotFoundAsync(id, cancellationToken);

        // Обновление полей
        powerUnit.Name = parameters.Name;
        powerUnit.NextMaintenanceDate = parameters.NextMaintenanceDate;
        powerUnit.SensorsCount = parameters.SensorsCount;

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var powerUnit = await context.PowerUnits
            .SingleOrNotFoundAsync(id, cancellationToken);

        context.PowerUnits.Remove(powerUnit);
        await context.SaveChangesAsync(cancellationToken);
    }
}