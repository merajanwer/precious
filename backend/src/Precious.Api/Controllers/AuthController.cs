using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Precious.Application.DTOs;
using Precious.Application.Services;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            return result.IsLockedOut
                ? StatusCode(StatusCodes.Status423Locked, new { message = result.ErrorMessage })
                : Unauthorized(new { message = result.ErrorMessage });
        }

        return Ok(result.Response);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserProfileDto> Me()
    {
        var subjectId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var username = User.FindFirstValue("unique_name") ?? User.Identity?.Name ?? string.Empty;
        var displayName = User.FindFirstValue(ClaimTypes.Name) ?? username;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        int? TryInt(string claim) => int.TryParse(User.FindFirstValue(claim), out var v) ? v : null;
        long? TryLong(string claim) => long.TryParse(User.FindFirstValue(claim), out var v) ? v : null;

        return Ok(new UserProfileDto(
            SubjectId: subjectId,
            Username: username,
            DisplayName: displayName,
            Role: role,
            FranchiseeId: TryInt("franchisee_id"),
            FranchiseeCode: User.FindFirstValue("franchisee_code"),
            VillageId: TryInt("village_id"),
            StudentId: TryLong("student_id"),
            RollNo: User.FindFirstValue("roll_no")));
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var subjectId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var changed = await _authService.ChangePasswordAsync(subjectId, role, request, cancellationToken);
        if (!changed)
        {
            return BadRequest(new { message = "Current password is invalid or password update is unsupported for this account." });
        }

        return Ok(new { message = "Password updated successfully." });
    }
}
