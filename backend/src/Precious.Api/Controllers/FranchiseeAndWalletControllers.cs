using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/franchisees")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
public sealed class FranchiseesController : ControllerBase
{
    private readonly IFranchiseeWalletService _service;

    public FranchiseesController(IFranchiseeWalletService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FranchiseeAccountEntity>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _service.GetFranchiseesAsync(cancellationToken));

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> SetStatus(int id, [FromQuery] bool isActive, CancellationToken cancellationToken)
        => await _service.SetFranchiseeStatusAsync(id, isActive, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("{id:int}/course-fees")]
    public async Task<ActionResult<FranchiseeCourseFeeEntity>> GetCourseFees(int id, CancellationToken cancellationToken)
    {
        var item = await _service.GetCourseFeesAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPut("{id:int}/course-fees")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> SaveCourseFees(int id, [FromBody] FranchiseeCourseFeeRequest request, CancellationToken cancellationToken)
    {
        await _service.SaveCourseFeesAsync(id, request, cancellationToken);
        return NoContent();
    }
}

[ApiController]
[Route("api/wallet")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
public sealed class WalletController : ControllerBase
{
    private readonly IFranchiseeWalletService _walletService;
    private readonly IPaymentVerificationService _paymentVerifier;

    public WalletController(IFranchiseeWalletService walletService, IPaymentVerificationService paymentVerifier)
    {
        _walletService = walletService;
        _paymentVerifier = paymentVerifier;
    }

    private (string Role, int? FranchiseeId) Claims()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? fid = int.TryParse(User.FindFirstValue("franchisee_id"), out var f) ? f : null;
        return (role, fid);
    }

    [HttpGet("balance")]
    public async Task<ActionResult<object>> GetBalance([FromQuery] int? franchiseeId, CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        var targetId = role == AppRoles.Franchisee ? fid ?? 0 : franchiseeId ?? fid ?? 0;
        if (targetId <= 0)
            return BadRequest(new { message = "FranchiseeId is required." });

        var balance = await _walletService.GetWalletBalanceAsync(targetId, cancellationToken);
        return Ok(new { franchiseeId = targetId, balance });
    }

    [HttpGet("ledger")]
    public async Task<ActionResult<IReadOnlyList<WalletLedgerEntryEntity>>> GetLedger([FromQuery] int? franchiseeId, CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        return Ok(await _walletService.GetWalletLedgerAsync(role, fid, franchiseeId, cancellationToken));
    }

    [HttpPost("recharge")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<object>> Recharge([FromBody] WalletTransactionRequest request, CancellationToken cancellationToken)
    {
        var id = await _walletService.RechargeWalletAsync(request, cancellationToken);
        var balance = await _walletService.GetWalletBalanceAsync(request.FranchiseeId, cancellationToken);
        return Ok(new { entryId = id, balance });
    }

    [HttpPost("deduct")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<ActionResult<object>> Deduct([FromBody] WalletTransactionRequest request, CancellationToken cancellationToken)
    {
        var (succeeded, error, entryId) = await _walletService.DeductWalletAsync(request, cancellationToken);
        if (!succeeded)
            return BadRequest(new { message = error });

        var balance = await _walletService.GetWalletBalanceAsync(request.FranchiseeId, cancellationToken);
        return Ok(new { entryId, balance });
    }

    [HttpPost("payments/razorpay/verify")]
    public async Task<ActionResult<object>> VerifyRazorpay([FromBody] RazorpayVerifyRequest request, CancellationToken cancellationToken)
    {
        if (!_paymentVerifier.VerifyRazorpaySignature(request.OrderId, request.PaymentId, request.Signature))
            return BadRequest(new { message = "Razorpay payment signature verification failed." });

        var (role, fid) = Claims();
        var targetFranch = role == AppRoles.Franchisee ? fid ?? 0 : request.FranchiseeId ?? fid ?? 0;
        if (targetFranch <= 0)
            return BadRequest(new { message = "FranchiseeId is required for wallet credit." });

        var entryId = await _walletService.RechargeWalletAsync(new WalletTransactionRequest
        {
            FranchiseeId = targetFranch,
            Amount = request.AmountInr,
            Remark = $"Razorpay verified payment {request.PaymentId}"
        }, cancellationToken);

        return Ok(new { verified = true, entryId });
    }

    [HttpPost("payments/phonepe/verify")]
    public async Task<ActionResult<object>> VerifyPhonePe([FromBody] PhonePeVerifyRequest request, CancellationToken cancellationToken)
    {
        if (!_paymentVerifier.VerifyPhonePeChecksum(request.Base64Response, request.XVerifyHeader))
            return BadRequest(new { message = "PhonePe checksum verification failed." });

        var (role, fid) = Claims();
        var targetFranch = role == AppRoles.Franchisee ? fid ?? 0 : request.FranchiseeId ?? fid ?? 0;
        if (targetFranch <= 0)
            return BadRequest(new { message = "FranchiseeId is required for wallet credit." });

        var entryId = await _walletService.RechargeWalletAsync(new WalletTransactionRequest
        {
            FranchiseeId = targetFranch,
            Amount = request.AmountInr,
            Remark = "PhonePe verified wallet recharge"
        }, cancellationToken);

        return Ok(new { verified = true, entryId });
    }
}
