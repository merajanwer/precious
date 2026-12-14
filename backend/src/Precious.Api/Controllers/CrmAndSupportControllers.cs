using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/crm")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
public sealed class OperationsCrmController : ControllerBase
{
    private readonly ICrmService _service;

    public OperationsCrmController(ICrmService service)
    {
        _service = service;
    }

    [HttpGet("telecalling")]
    public async Task<ActionResult<IReadOnlyList<TelecallingEntity>>> GetTelecalling(CancellationToken cancellationToken)
        => Ok(await _service.GetTelecallingAsync(cancellationToken));

    [HttpPost("telecalling")]
    public async Task<ActionResult<object>> CreateTelecalling([FromBody] UpsertTelecallingRequest request, CancellationToken cancellationToken)
    {
        var id = await _service.CreateTelecallingAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTelecalling), new { id }, new { id });
    }

    [HttpPut("telecalling/{id:int}")]
    public async Task<IActionResult> UpdateTelecalling(int id, [FromBody] UpsertTelecallingRequest request, CancellationToken cancellationToken)
        => await _service.UpdateTelecallingAsync(id, request, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("seminars")]
    public async Task<ActionResult<IReadOnlyList<SeminarEntity>>> GetSeminars(CancellationToken cancellationToken)
        => Ok(await _service.GetSeminarsAsync(cancellationToken));

    [HttpPost("seminars")]
    public async Task<ActionResult<object>> CreateSeminar([FromBody] CreateSeminarRequest request, CancellationToken cancellationToken)
    {
        var id = await _service.CreateSeminarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetSeminars), new { id }, new { id });
    }

    [HttpGet("lwes")]
    public async Task<ActionResult<IReadOnlyList<LearnWithEarnEntity>>> GetLwes(CancellationToken cancellationToken)
        => Ok(await _service.GetLwesAsync(cancellationToken));

    [HttpPost("lwes")]
    public async Task<ActionResult<object>> CreateLwes([FromBody] CreateLwesRequest request, CancellationToken cancellationToken)
    {
        var (id, employeeCode) = await _service.CreateLwesAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetLwes), new { id }, new { id, employeeCode });
    }
}

[ApiController]
[Route("api/support")]
[Authorize]
public sealed class ServicesAndSupportController : ControllerBase
{
    private readonly ISupportService _service;

    public ServicesAndSupportController(ISupportService service)
    {
        _service = service;
    }

    [HttpGet("hardware")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<IReadOnlyList<HardwareStatusRecord>>> GetHardware(CancellationToken cancellationToken)
        => Ok(await _service.GetHardwareTicketsAsync(cancellationToken));

    [HttpPost("hardware")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreateHardware([FromBody] CreateHardwareTicketRequest request, CancellationToken cancellationToken)
    {
        var (id, hid, due) = await _service.CreateHardwareTicketAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetHardware), new { id }, new { id, hid, dueAmount = due });
    }

    [HttpPatch("hardware/{id:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> UpdateHardware(
        int id,
        [FromQuery] string productStatus,
        [FromQuery] decimal amountCharged,
        [FromQuery] decimal amountReceived,
        CancellationToken cancellationToken)
        => await _service.UpdateHardwareStatusAsync(id, productStatus, amountCharged, amountReceived, cancellationToken)
            ? NoContent()
            : NotFound();

    [HttpGet("placements")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<IReadOnlyList<PlacementEntity>>> GetPlacements(CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? vid = int.TryParse(User.FindFirstValue("village_id"), out var v) ? v : null;
        return Ok(await _service.GetPlacementsAsync(role, vid, cancellationToken));
    }

    [HttpPost("placements")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<object>> CreatePlacement([FromBody] CreatePlacementRequest request, CancellationToken cancellationToken)
    {
        var id = await _service.CreatePlacementAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPlacements), new { id }, new { id });
    }

    [HttpDelete("placements/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeletePlacement(int id, CancellationToken cancellationToken)
        => await _service.DeletePlacementAsync(id, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("complaints")]
    public async Task<ActionResult<IReadOnlyList<ComplainQueryEntity>>> GetComplaints(CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? fid = int.TryParse(User.FindFirstValue("franchisee_id"), out var f) ? f : null;
        long? sid = long.TryParse(User.FindFirstValue("student_id"), out var s) ? s : null;
        return Ok(await _service.GetComplaintsAsync(role, fid, sid, cancellationToken));
    }

    [HttpPost("complaints")]
    public async Task<ActionResult<object>> CreateComplaint([FromBody] CreateComplainQueryRequest request, CancellationToken cancellationToken)
    {
        int? fid = int.TryParse(User.FindFirstValue("franchisee_id"), out var f) ? f : null;
        long? sid = long.TryParse(User.FindFirstValue("student_id"), out var s) ? s : null;
        var id = await _service.CreateComplaintAsync(request, fid, sid, cancellationToken);
        return CreatedAtAction(nameof(GetComplaints), new { id }, new { id });
    }

    [HttpDelete("complaints/{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteComplaint(int id, CancellationToken cancellationToken)
        => await _service.DeleteComplaintAsync(id, cancellationToken) ? NoContent() : NotFound();
}
