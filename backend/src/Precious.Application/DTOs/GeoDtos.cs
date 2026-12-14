using System.ComponentModel.DataAnnotations;

namespace Precious.Application.DTOs;

public sealed record StateDto(int Id, string StateName);

public sealed record CityDto(int Cid, string CityName, int StateId, string StateName);

public sealed record VillageDto(int Vid, string VillageName, int CityId, string CityName, int StateId, string StateName);

public sealed class CreateStateRequest
{
    [Required]
    [MaxLength(100)]
    public string StateName { get; set; } = string.Empty;
}

public sealed class CreateCityRequest
{
    [Required]
    [MaxLength(100)]
    public string CityName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int StateId { get; set; }
}

public sealed class CreateVillageRequest
{
    [Required]
    [MaxLength(100)]
    public string VillageName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }
}

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize);
