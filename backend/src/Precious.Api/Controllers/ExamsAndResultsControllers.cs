using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/exams")]
[Authorize]
public sealed class ExamsController : ControllerBase
{
    private readonly IExamOperationsService _service;

    public ExamsController(IExamOperationsService service)
    {
        _service = service;
    }

    [HttpGet("batches")]
    public async Task<ActionResult<IReadOnlyList<BatchScheduleEntity>>> GetBatches(CancellationToken cancellationToken)
        => Ok(await _service.GetBatchesAsync(cancellationToken));

    [HttpPost("batches")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreateBatch([FromBody] UpsertBatchScheduleRequest request, CancellationToken cancellationToken)
    {
        var batchId = await _service.CreateBatchAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetBatches), new { batchId }, new { batchId });
    }

    [HttpPatch("batches/{batchId:int}/active")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> ToggleBatchActive(int batchId, [FromQuery] bool isActive, CancellationToken cancellationToken)
        => await _service.ToggleBatchActiveAsync(batchId, isActive, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("fee-config")]
    public async Task<ActionResult<ExamFeeConfigEntity>> GetFeeConfig(CancellationToken cancellationToken)
    {
        var config = await _service.GetLatestFeeConfigAsync(cancellationToken);
        return config is null ? NotFound() : Ok(config);
    }

    [HttpGet("forms")]
    public async Task<ActionResult<IReadOnlyList<ExamFormEntity>>> GetExamForms([FromQuery] long? studentId, CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        long? callerSid = long.TryParse(User.FindFirstValue("student_id"), out var v) ? v : null;
        return Ok(await _service.GetExamFormsAsync(studentId, role, callerSid, cancellationToken));
    }

    [HttpPost("forms")]
    public async Task<ActionResult<object>> SubmitExamForm([FromBody] CreateExamFormRequest request, CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        long? callerSid = long.TryParse(User.FindFirstValue("student_id"), out var v) ? v : null;
        try
        {
            var examId = await _service.SubmitExamFormAsync(request, role, callerSid, cancellationToken);
            return CreatedAtAction(nameof(GetExamForms), new { examId }, new { examId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("admit-cards/student/{studentId:long}")]
    public async Task<ActionResult<IReadOnlyList<AdmitCardEntity>>> GetAdmitCards(long studentId, CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        long? callerSid = long.TryParse(User.FindFirstValue("student_id"), out var v) ? v : null;
        return Ok(await _service.GetAdmitCardsAsync(studentId, role, callerSid, cancellationToken));
    }

    [HttpPost("admit-cards")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> IssueAdmitCards([FromBody] IssueAdmitCardRequest request, CancellationToken cancellationToken)
    {
        var ok = await _service.IssueAdmitCardsAsync(request, cancellationToken);
        return ok ? Ok(new { message = "Admit cards issued and student admit status enabled." }) : BadRequest(new { message = "Invalid student or paper list." });
    }
}

[ApiController]
[Route("api/results")]
[Authorize]
public sealed class ResultsController : ControllerBase
{
    private readonly IResultAndCertificateService _service;

    public ResultsController(IResultAndCertificateService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<IReadOnlyList<ResultEntity>>> GetAll(CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? vid = int.TryParse(User.FindFirstValue("village_id"), out var v) ? v : null;
        return Ok(await _service.GetResultsAsync(role, vid, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> SaveResult([FromBody] CreateResultRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var saved = await _service.SaveResultAsync(request, cancellationToken);
            if (saved is null)
                return NotFound(new { message = "Student not found or paper marks missing." });

            return Ok(new
            {
                resultId = saved.Value.ResultId,
                totalObtained = saved.Value.TotalObtained,
                totalMaximum = saved.Value.TotalMaximum,
                percentage = saved.Value.Percentage,
                grade = saved.Value.Grade
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{resultId:long}/publish")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> SetPublish(long resultId, [FromQuery] bool isPublished, CancellationToken cancellationToken)
        => await _service.SetPublishStatusAsync(resultId, isPublished, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("marksheet/{studentId:long}")]
    public async Task<ActionResult<MarksheetPrintDto>> GetMarksheet(long studentId, CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? vid = int.TryParse(User.FindFirstValue("village_id"), out var v) ? v : null;
        long? sid = long.TryParse(User.FindFirstValue("student_id"), out var s) ? s : null;
        var dto = await _service.GetMarksheetAsync(studentId, role, vid, sid, cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet("certificate-requests")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<IReadOnlyList<CertificateRequestEntity>>> GetCertificateRequests(CancellationToken cancellationToken)
        => Ok(await _service.GetCertificateRequestsAsync(cancellationToken));

    [HttpPost("certificate-requests")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<object>> CreateCertificateRequest([FromBody] CreateCertificateRequestDto request, CancellationToken cancellationToken)
    {
        var sid = await _service.CreateCertificateRequestAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCertificateRequests), new { sid }, new { sid });
    }

    [HttpPatch("certificate-requests/{sid:long}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> UpdateCertificateRequest(
        long sid,
        [FromQuery] string certificateStatus,
        [FromQuery] string feeStatus,
        [FromQuery] string deliveryStatus,
        CancellationToken cancellationToken)
        => await _service.UpdateCertificateStatusAsync(sid, certificateStatus, feeStatus, deliveryStatus, cancellationToken)
            ? NoContent()
            : NotFound();
}
