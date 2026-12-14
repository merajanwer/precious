using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/questions")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
public sealed class QuestionBankController : ControllerBase
{
    private readonly IQuestionBankService _service;

    public QuestionBankController(IQuestionBankService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<QuestionPaperEntity>>> GetAll(
        [FromQuery] int? courseId,
        [FromQuery] int? pid,
        CancellationToken cancellationToken)
        => Ok(await _service.GetQuestionsAsync(courseId, pid, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] UpsertQuestionRequest request, CancellationToken cancellationToken)
    {
        var id = await _service.CreateQuestionAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }

    [HttpPut("{questId:long}")]
    public async Task<IActionResult> Update(long questId, [FromBody] UpsertQuestionRequest request, CancellationToken cancellationToken)
        => await _service.UpdateQuestionAsync(questId, request, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{questId:long}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(long questId, CancellationToken cancellationToken)
        => await _service.DeleteQuestionAsync(questId, cancellationToken) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/online-exam")]
[Authorize]
public sealed class OnlineExamController : ControllerBase
{
    private readonly IQuestionBankService _service;

    public OnlineExamController(IQuestionBankService service)
    {
        _service = service;
    }

    [HttpPost("papers/{pid:int}/start")]
    public async Task<ActionResult<StartOnlineExamResponse>> StartExam(int pid, CancellationToken cancellationToken)
    {
        var response = await _service.StartOnlineExamAsync(pid, cancellationToken);
        return response is null ? NotFound(new { message = "Paper not found." }) : Ok(response);
    }

    [HttpPost("papers/{pid:int}/submit")]
    public async Task<ActionResult<OnlineExamSubmissionResult>> SubmitExam(
        int pid,
        [FromBody] SubmitOnlineExamRequest request,
        CancellationToken cancellationToken)
    {
        var identifier = User.FindFirstValue("roll_no")
            ?? User.FindFirstValue("unique_name")
            ?? User.Identity?.Name
            ?? "CANDIDATE";

        var result = await _service.SubmitOnlineExamAsync(pid, identifier, request, cancellationToken);
        return result is null ? NotFound(new { message = "Paper not found." }) : Ok(result);
    }

    [HttpGet("results")]
    public async Task<ActionResult<IReadOnlyList<OnlineResultSummary>>> GetResults(
        [FromQuery] string? rollNo,
        CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var username = User.FindFirstValue("roll_no") ?? User.FindFirstValue("unique_name");
        return Ok(await _service.GetOnlineResultsAsync(rollNo, role, username, cancellationToken));
    }
}
