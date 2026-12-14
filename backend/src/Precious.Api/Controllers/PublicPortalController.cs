using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Precious.Application.DTOs;
using Precious.Application.Services;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/public")]
[AllowAnonymous]
public sealed class PublicPortalController : ControllerBase
{
    private readonly IPublicPortalService _publicPortalService;
    private readonly IEnquiryService _enquiryService;

    public PublicPortalController(IPublicPortalService publicPortalService, IEnquiryService enquiryService)
    {
        _publicPortalService = publicPortalService;
        _enquiryService = enquiryService;
    }

    [HttpGet("courses")]
    public async Task<ActionResult<IReadOnlyList<CourseCatalogDto>>> GetCourses([FromQuery] string? search, CancellationToken cancellationToken)
        => Ok(await _publicPortalService.GetCoursesAsync(search, cancellationToken));

    [HttpGet("verify-student")]
    public async Task<ActionResult<StudentVerificationDto>> VerifyStudent(
        [FromQuery] string? rollNo,
        [FromQuery] string? candidateName,
        [FromQuery] string? dateOfBirth,
        [FromQuery] long? studentId,
        CancellationToken cancellationToken)
    {
        var result = await _publicPortalService.VerifyStudentAsync(rollNo, candidateName, dateOfBirth, studentId, cancellationToken);
        return result is null ? NotFound(new { message = "Invalid student registration details or roll number not found." }) : Ok(result);
    }

    [HttpGet("results")]
    public async Task<ActionResult<PublicResultDto>> LookupResult([FromQuery] string rollNo, CancellationToken cancellationToken)
    {
        var (found, isPublished, message, result) = await _publicPortalService.LookupResultAsync(rollNo, cancellationToken);
        if (!found)
            return NotFound(new { message });
        if (!isPublished)
            return StatusCode(StatusCodes.Status403Forbidden, new { message });

        return Ok(result);
    }

    [HttpGet("hardware-status/{id:int}")]
    public async Task<ActionResult<HardwareStatusDto>> LookupHardwareStatus(int id, CancellationToken cancellationToken)
    {
        var result = await _publicPortalService.LookupHardwareStatusAsync(id, cancellationToken);
        return result is null ? NotFound(new { message = "Hardware Service HID not found." }) : Ok(result);
    }

    [HttpPost("enquiries")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<object>> SubmitEnquiry([FromBody] CreatePublicEnquiryRequest request, CancellationToken cancellationToken)
    {
        var sid = await _enquiryService.CreateEnquiryAsync(request, cancellationToken);
        return CreatedAtAction(nameof(SubmitEnquiry), new { sid }, new
        {
            sid,
            message = "Enquiry submitted successfully. Our counselor will contact you shortly."
        });
    }

    [HttpPost("franchisee-applications")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<object>> SubmitFranchiseeApplication([FromBody] CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken)
    {
        var id = await _publicPortalService.SubmitFranchiseeApplicationAsync(request, cancellationToken);
        return CreatedAtAction(nameof(SubmitFranchiseeApplication), new { id }, new
        {
            id,
            message = "Franchisee application received. Account activation is pending Head Office approval."
        });
    }
}
