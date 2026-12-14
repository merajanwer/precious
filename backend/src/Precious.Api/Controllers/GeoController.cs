using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/geo")]
[Authorize]
public sealed class GeoController : ControllerBase
{
    private readonly IGeoService _geoService;

    public GeoController(IGeoService geoService)
    {
        _geoService = geoService;
    }

    [HttpGet("states")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<StateDto>>> GetStates([FromQuery] string? search, CancellationToken cancellationToken)
        => Ok(await _geoService.GetStatesAsync(search, cancellationToken));

    [HttpPost("states")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreateState([FromBody] CreateStateRequest request, CancellationToken cancellationToken)
    {
        var id = await _geoService.CreateStateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetStates), new { id }, new { id, stateName = request.StateName.Trim() });
    }

    [HttpDelete("states/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteState(int id, CancellationToken cancellationToken)
        => await _geoService.DeleteStateAsync(id, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("cities")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CityDto>>> GetCities([FromQuery] int? stateId, [FromQuery] string? search, CancellationToken cancellationToken)
        => Ok(await _geoService.GetCitiesAsync(stateId, search, cancellationToken));

    [HttpPost("cities")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreateCity([FromBody] CreateCityRequest request, CancellationToken cancellationToken)
    {
        var cid = await _geoService.CreateCityAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCities), new { cid }, new { cid, cityName = request.CityName.Trim(), stateId = request.StateId });
    }

    [HttpDelete("cities/{cid:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteCity(int cid, CancellationToken cancellationToken)
        => await _geoService.DeleteCityAsync(cid, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("villages")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<VillageDto>>> GetVillages([FromQuery] int? cityId, [FromQuery] string? search, CancellationToken cancellationToken)
        => Ok(await _geoService.GetVillagesAsync(cityId, search, cancellationToken));

    [HttpPost("villages")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreateVillage([FromBody] CreateVillageRequest request, CancellationToken cancellationToken)
    {
        var vid = await _geoService.CreateVillageAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetVillages), new { vid }, new { vid, villageName = request.VillageName.Trim(), cityId = request.CityId });
    }

    [HttpDelete("villages/{vid:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteVillage(int vid, CancellationToken cancellationToken)
        => await _geoService.DeleteVillageAsync(vid, cancellationToken) ? NoContent() : NotFound();
}
