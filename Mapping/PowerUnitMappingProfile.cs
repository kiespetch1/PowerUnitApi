using TestApi.Entities;
using TestApi.Extensions;
using TestApi.Models;

namespace TestApi.Mapping;

/// <summary>
///     Профиль маппера для <see cref="PowerUnit" />
/// </summary>
public class PowerUnitMappingProfile : MappingProfileBase
{
    /// <summary />
    public PowerUnitMappingProfile()
    {
        CreateMap<PowerUnit, PowerUnitModel>();

        CreateMapForCollectionResult<PowerUnit, PowerUnitModel>();
    }
}