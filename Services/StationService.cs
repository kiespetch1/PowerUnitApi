using Microsoft.EntityFrameworkCore;
using TestApi.Abstractions;
using TestApi.Data;
using TestApi.Entities;
using TestApi.Extensions;
using TestApi.Models;
using TestApi.Models.Common;

namespace TestApi.Services;

/// <summary>
///     Сервис для работы со станциями
/// </summary>
public class StationService(DatabaseContext context) : IStationService
{
    /// <inheritdoc />
    public async Task<CollectionResult<Station>> GetFilteredAsync(
        StationsQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var query = context.Stations.AsQueryable();

        if (parameters.StationIds != null && parameters.StationIds.Count > 0)
        {
            query = query.Where(x => parameters.StationIds.Contains(x.Id));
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

        if (parameters.HasPowerUnits.HasValue)
        {
            if (parameters.HasPowerUnits.Value)
            {
                query = query.Where(x => x.PowerUnits.Any());
            }
            else
            {
                query = query.Where(x => !x.PowerUnits.Any());
            }
        }

        if (parameters.MinPowerUnitsCount.HasValue)
        {
            query = query.Where(x => x.PowerUnits.Count >= parameters.MinPowerUnitsCount.Value);
        }

        if (parameters.MaxPowerUnitsCount.HasValue)
        {
            query = query.Where(x => x.PowerUnits.Count <= parameters.MaxPowerUnitsCount.Value);
        }

        // Include связанных данных
        query = query.Include(x => x.PowerUnits);

        return await query.ToCollectionResultAsync(parameters, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Station> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Stations
            .Include(x => x.PowerUnits)
            .SingleOrNotFoundAsync(id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Guid> CreateAsync(CreateStationParameters parameters, CancellationToken cancellationToken = default)
    {
        var station = new Station
        {
            Name = parameters.Name,
            CreatedAt = DateTime.UtcNow
        };

        context.Stations.Add(station);
        await context.SaveChangesAsync(cancellationToken);

        return station.Id;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Guid id, UpdateStationParameters parameters, CancellationToken cancellationToken = default)
    {
        var station = await context.Stations
            .SingleOrNotFoundAsync(id, cancellationToken);

        // Обновление полей
        station.Name = parameters.Name;

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var station = await context.Stations
            .SingleOrNotFoundAsync(id, cancellationToken);

        context.Stations.Remove(station);
        await context.SaveChangesAsync(cancellationToken);
    }
}