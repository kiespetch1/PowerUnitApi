using TestApi.Entities;
using TestApi.Extensions;
using TestApi.Models;

namespace TestApi.Mapping;

/// <summary>
///     Профиль маппера для <see cref="Station" />
/// </summary>
public class StationMappingProfile : MappingProfileBase
{
    /// <summary />
    public StationMappingProfile()
    {
        CreateMap<Station, StationModel>();

        CreateMapForCollectionResult<Station, StationModel>();
    }
}