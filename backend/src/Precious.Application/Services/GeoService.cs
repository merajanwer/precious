using Precious.Application.DTOs;
using Precious.Application.Interfaces;

namespace Precious.Application.Services;

public interface IGeoService
{
    Task<IReadOnlyList<StateDto>> GetStatesAsync(string? search, CancellationToken cancellationToken = default);
    Task<int> CreateStateAsync(CreateStateRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteStateAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CityDto>> GetCitiesAsync(int? stateId, string? search, CancellationToken cancellationToken = default);
    Task<int> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteCityAsync(int cid, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VillageDto>> GetVillagesAsync(int? cityId, string? search, CancellationToken cancellationToken = default);
    Task<int> CreateVillageAsync(CreateVillageRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteVillageAsync(int vid, CancellationToken cancellationToken = default);
}

public sealed class GeoService : IGeoService
{
    private readonly IGeoRepository _geoRepository;

    public GeoService(IGeoRepository geoRepository)
    {
        _geoRepository = geoRepository;
    }

    public async Task<IReadOnlyList<StateDto>> GetStatesAsync(string? search, CancellationToken cancellationToken = default)
    {
        var items = await _geoRepository.GetStatesAsync(search?.Trim(), cancellationToken);
        return items.Select(s => new StateDto(s.Id, s.State)).ToList();
    }

    public Task<int> CreateStateAsync(CreateStateRequest request, CancellationToken cancellationToken = default)
        => _geoRepository.CreateStateAsync(request.StateName.Trim(), cancellationToken);

    public Task<bool> DeleteStateAsync(int id, CancellationToken cancellationToken = default)
        => _geoRepository.DeleteStateAsync(id, cancellationToken);

    public async Task<IReadOnlyList<CityDto>> GetCitiesAsync(int? stateId, string? search, CancellationToken cancellationToken = default)
    {
        var items = await _geoRepository.GetCitiesAsync(stateId, search?.Trim(), cancellationToken);
        return items.Select(c => new CityDto(c.Cid, c.CityName, c.StateId, c.StateName)).ToList();
    }

    public Task<int> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken = default)
        => _geoRepository.CreateCityAsync(request.CityName.Trim(), request.StateId, cancellationToken);

    public Task<bool> DeleteCityAsync(int cid, CancellationToken cancellationToken = default)
        => _geoRepository.DeleteCityAsync(cid, cancellationToken);

    public async Task<IReadOnlyList<VillageDto>> GetVillagesAsync(int? cityId, string? search, CancellationToken cancellationToken = default)
    {
        var items = await _geoRepository.GetVillagesAsync(cityId, search?.Trim(), cancellationToken);
        return items.Select(v => new VillageDto(v.Vid, v.VillageName, v.CityId, v.CityName, v.StateId, v.StateName)).ToList();
    }

    public Task<int> CreateVillageAsync(CreateVillageRequest request, CancellationToken cancellationToken = default)
        => _geoRepository.CreateVillageAsync(request.VillageName.Trim(), request.CityId, cancellationToken);

    public Task<bool> DeleteVillageAsync(int vid, CancellationToken cancellationToken = default)
        => _geoRepository.DeleteVillageAsync(vid, cancellationToken);
}
