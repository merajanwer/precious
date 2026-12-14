using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/fees")]
[Authorize]
public sealed class FeesController : ControllerBase
{
    private readonly IFeeAndVoucherService _service;

    public FeesController(IFeeAndVoucherService service)
    {
        _service = service;
    }

    private (string Role, int? VillageId, long? StudentId) Claims()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? vid = int.TryParse(User.FindFirstValue("village_id"), out var v) ? v : null;
        long? sid = long.TryParse(User.FindFirstValue("student_id"), out var s) ? s : null;
        return (role, vid, sid);
    }

    [HttpGet("receipts")]
    public async Task<ActionResult<IReadOnlyList<FeeReceiptEntity>>> GetReceipts([FromQuery] long? studentId, CancellationToken cancellationToken)
    {
        var (role, vid, sid) = Claims();
        return Ok(await _service.GetFeeReceiptsAsync(role, vid, sid, studentId, cancellationToken));
    }

    [HttpPost("receipts")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<object>> CollectReceipt([FromBody] CreateFeeReceiptRequest request, CancellationToken cancellationToken)
    {
        var (role, vid, _) = Claims();
        try
        {
            var created = await _service.CollectFeeAsync(request, role, vid, cancellationToken);
            if (created is null)
                return NotFound(new { message = "Student not found." });

            return Ok(new { feeReceiptId = created.Value.ReceiptId, total = created.Value.Total, grandTotal = created.Value.GrandTotal });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("plans")]
    public async Task<ActionResult<IReadOnlyList<FeePaymentPlanEntity>>> GetPlans([FromQuery] long? studentId, CancellationToken cancellationToken)
    {
        var (role, vid, sid) = Claims();
        return Ok(await _service.GetFeePlansAsync(role, vid, sid, studentId, cancellationToken));
    }

    [HttpPost("plans")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
    public async Task<ActionResult<object>> CreatePlan([FromBody] CreateFeePlanRequest request, CancellationToken cancellationToken)
    {
        var (role, vid, _) = Claims();
        try
        {
            var ffpId = await _service.CreateFeePlanAsync(request, role, vid, cancellationToken);
            return CreatedAtAction(nameof(GetPlans), new { ffpId }, new { ffpId });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("student/{studentId:long}/summary")]
    public async Task<ActionResult<StudentFeeSummaryDto>> GetStudentSummary(long studentId, CancellationToken cancellationToken)
    {
        var (role, vid, sid) = Claims();
        var summary = await _service.GetStudentFeeSummaryAsync(studentId, role, vid, sid, cancellationToken);
        return summary is null ? NotFound() : Ok(summary);
    }
}

[ApiController]
[Route("api/accounts")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
public sealed class AccountsController : ControllerBase
{
    private readonly IFeeAndVoucherService _service;

    public AccountsController(IFeeAndVoucherService service)
    {
        _service = service;
    }

    private (string Role, int? FranchiseeId) Claims()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? fid = int.TryParse(User.FindFirstValue("franchisee_id"), out var f) ? f : null;
        return (role, fid);
    }

    [HttpGet("heads")]
    public async Task<ActionResult<IReadOnlyList<AccountHeadEntity>>> GetHeads(CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        return Ok(await _service.GetAccountHeadsAsync(role, fid, cancellationToken));
    }

    [HttpPost("heads")]
    public async Task<ActionResult<object>> CreateHead([FromBody] CreateAccountHeadRequest request, CancellationToken cancellationToken)
    {
        var (_, fid) = Claims();
        var accountId = await _service.CreateAccountHeadAsync(request, fid, cancellationToken);
        return CreatedAtAction(nameof(GetHeads), new { accountId }, new { accountId });
    }

    [HttpGet("vouchers")]
    public async Task<ActionResult<IReadOnlyList<ExpenseVoucherEntity>>> GetVouchers(CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        return Ok(await _service.GetExpenseVouchersAsync(role, fid, cancellationToken));
    }

    [HttpPost("vouchers")]
    public async Task<ActionResult<object>> CreateVoucher([FromBody] CreateExpenseVoucherRequest request, CancellationToken cancellationToken)
    {
        var (_, fid) = Claims();
        var voucherNo = await _service.CreateExpenseVoucherAsync(request, fid, cancellationToken);
        return CreatedAtAction(nameof(GetVouchers), new { voucherNo }, new { voucherNo });
    }
}
