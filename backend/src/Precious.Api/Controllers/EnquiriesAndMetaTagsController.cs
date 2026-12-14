using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/enquiries")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
public sealed class EnquiriesController : ControllerBase
{
    private readonly IEnquiryService _enquiryService;

    public EnquiriesController(IEnquiryService enquiryService)
    {
        _enquiryService = enquiryService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentEnquiryRecord>>> GetAll([FromQuery] string? search, CancellationToken cancellationToken)
        => Ok(await _enquiryService.GetEnquiriesAsync(search, cancellationToken));

    [HttpPut("{sid:int}/followups")]
    public async Task<IActionResult> UpdateFollowUps(int sid, [FromBody] UpdateEnquiryFollowUpRequest request, CancellationToken cancellationToken)
        => await _enquiryService.UpdateFollowUpsAsync(sid, request, cancellationToken) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/metatags")]
public sealed class MetaTagsController : ControllerBase
{
    private readonly IMetaTagService _metaTagService;

    public MetaTagsController(IMetaTagService metaTagService)
    {
        _metaTagService = metaTagService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<MetaTagRecord>> GetByPage([FromQuery] string page, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(page))
            return BadRequest(new { message = "Query parameter 'page' is required." });

        var tag = await _metaTagService.GetByPageAsync(page, cancellationToken);
        return tag is null ? NotFound() : Ok(tag);
    }

    [HttpGet("all")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<IReadOnlyList<MetaTagRecord>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _metaTagService.GetAllAsync(cancellationToken));

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> Create([FromBody] UpsertMetaTagRequest request, CancellationToken cancellationToken)
    {
        var id = await _metaTagService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertMetaTagRequest request, CancellationToken cancellationToken)
        => await _metaTagService.UpdateAsync(id, request, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => await _metaTagService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
