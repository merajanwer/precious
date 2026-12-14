using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public sealed class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    private (string Role, int? VillageId, long? StudentId, string? FranchiseeCode) CallerClaims()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? vid = int.TryParse(User.FindFirstValue("village_id"), out var v) ? v : null;
        long? sid = long.TryParse(User.FindFirstValue("student_id"), out var s) ? s : null;
        var fCode = User.FindFirstValue("franchisee_code");
        return (role, vid, sid, fCode);
    }

    [HttpGet("me")]
    [Authorize(Roles = $"{AppRoles.Student},{AppRoles.ExamCandidate}")]
    public async Task<ActionResult<StudentDetailRecord>> GetMyProfile(CancellationToken cancellationToken)
    {
        var (role, vid, sid, _) = CallerClaims();
        if (!sid.HasValue)
            return NotFound();

        var student = await _studentService.GetStudentByIdAsync(sid.Value, role, vid, sid, cancellationToken);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<IReadOnlyList<StudentSummaryRecord>>> GetStudents([FromQuery] StudentFilterQuery query, CancellationToken cancellationToken)
    {
        var (role, vid, _, _) = CallerClaims();
        return Ok(await _studentService.GetStudentsAsync(query, role, vid, cancellationToken));
    }

    [HttpGet("{id:long}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee},{AppRoles.Student},{AppRoles.ExamCandidate}")]
    public async Task<ActionResult<StudentDetailRecord>> GetStudent(long id, CancellationToken cancellationToken)
    {
        var (role, vid, sid, _) = CallerClaims();
        var record = await _studentService.GetStudentByIdAsync(id, role, vid, sid, cancellationToken);
        return record is null ? NotFound() : Ok(record);
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<CreateStudentResponse>> RegisterStudent([FromBody] UpsertStudentRequest request, CancellationToken cancellationToken)
    {
        var (role, vid, _, fCode) = CallerClaims();
        try
        {
            var created = await _studentService.RegisterStudentAsync(request, role, fCode, vid, cancellationToken);
            return CreatedAtAction(nameof(GetStudent), new { id = created.StudentId }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<IActionResult> UpdateStudent(long id, [FromBody] UpsertStudentRequest request, CancellationToken cancellationToken)
    {
        var (role, vid, _, _) = CallerClaims();
        try
        {
            var (found, forbidden) = await _studentService.UpdateStudentAsync(id, request, role, vid, cancellationToken);
            if (!found) return NotFound();
            if (forbidden) return Forbid();
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:long}/verify")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> SetVerification(long id, [FromQuery] bool isVerified, CancellationToken cancellationToken)
        => await _studentService.SetVerificationStatusAsync(id, isVerified, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{id:long}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Franchisee}")]
    public async Task<IActionResult> DeleteStudent(long id, CancellationToken cancellationToken)
    {
        var (role, vid, _, _) = CallerClaims();
        var (found, forbidden) = await _studentService.DeleteStudentAsync(id, role, vid, cancellationToken);
        if (!found) return NotFound();
        if (forbidden) return Forbid();
        return NoContent();
    }
}
