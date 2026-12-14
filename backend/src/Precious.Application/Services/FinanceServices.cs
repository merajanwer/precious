using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Application.Services;

public interface IFeeAndVoucherService
{
    Task<IReadOnlyList<AccountHeadEntity>> GetAccountHeadsAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<long> CreateAccountHeadAsync(CreateAccountHeadRequest request, int? callerFranchiseeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpenseVoucherEntity>> GetExpenseVouchersAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<long> CreateExpenseVoucherAsync(CreateExpenseVoucherRequest request, int? callerFranchiseeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeePaymentPlanEntity>> GetFeePlansAsync(string callerRole, int? callerVillageId, long? callerStudentId, long? studentId, CancellationToken cancellationToken = default);
    Task<long> CreateFeePlanAsync(CreateFeePlanRequest request, string callerRole, int? callerVillageId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeeReceiptEntity>> GetFeeReceiptsAsync(string callerRole, int? callerVillageId, long? callerStudentId, long? studentId, CancellationToken cancellationToken = default);
    Task<(long ReceiptId, long Total, decimal GrandTotal)?> CollectFeeAsync(CreateFeeReceiptRequest request, string callerRole, int? callerVillageId, CancellationToken cancellationToken = default);
    Task<StudentFeeSummaryDto?> GetStudentFeeSummaryAsync(long studentId, string callerRole, int? callerVillageId, long? callerStudentId, CancellationToken cancellationToken = default);
}

public sealed class FeeAndVoucherService : IFeeAndVoucherService
{
    private readonly IFeeAndVoucherRepository _feeRepo;
    private readonly IStudentRepository _studentRepo;

    public FeeAndVoucherService(IFeeAndVoucherRepository feeRepo, IStudentRepository studentRepo)
    {
        _feeRepo = feeRepo;
        _studentRepo = studentRepo;
    }

    public Task<IReadOnlyList<AccountHeadEntity>> GetAccountHeadsAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _feeRepo.GetAccountHeadsAsync(callerRole == AppRoles.Franchisee ? callerFranchiseeId : null, cancellationToken);

    public Task<long> CreateAccountHeadAsync(CreateAccountHeadRequest request, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _feeRepo.CreateAccountHeadAsync(request.Name.Trim(), callerFranchiseeId, cancellationToken);

    public Task<IReadOnlyList<ExpenseVoucherEntity>> GetExpenseVouchersAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _feeRepo.GetExpenseVouchersAsync(callerRole == AppRoles.Franchisee ? callerFranchiseeId : null, cancellationToken);

    public Task<long> CreateExpenseVoucherAsync(CreateExpenseVoucherRequest request, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _feeRepo.CreateExpenseVoucherAsync(request, callerFranchiseeId, cancellationToken);

    public Task<IReadOnlyList<FeePaymentPlanEntity>> GetFeePlansAsync(string callerRole, int? callerVillageId, long? callerStudentId, long? studentId, CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate)
            return _feeRepo.GetFeePlansAsync(null, callerStudentId ?? -1, cancellationToken);

        return _feeRepo.GetFeePlansAsync(callerRole == AppRoles.Franchisee ? callerVillageId ?? -1 : null, studentId, cancellationToken);
    }

    public async Task<long> CreateFeePlanAsync(CreateFeePlanRequest request, string callerRole, int? callerVillageId, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepo.GetStudentByIdAsync(request.StudentId, cancellationToken)
            ?? throw new ArgumentException("Student not found.");

        if (callerRole == AppRoles.Franchisee && student.Fvid != callerVillageId)
            throw new UnauthorizedAccessException("Cannot create payment plan for another center's student.");

        return await _feeRepo.CreateFeePlanAsync(request, cancellationToken);
    }

    public Task<IReadOnlyList<FeeReceiptEntity>> GetFeeReceiptsAsync(string callerRole, int? callerVillageId, long? callerStudentId, long? studentId, CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate)
            return _feeRepo.GetFeeReceiptsAsync(null, callerStudentId ?? -1, cancellationToken);

        return _feeRepo.GetFeeReceiptsAsync(callerRole == AppRoles.Franchisee ? callerVillageId ?? -1 : null, studentId, cancellationToken);
    }

    public async Task<(long ReceiptId, long Total, decimal GrandTotal)?> CollectFeeAsync(CreateFeeReceiptRequest request, string callerRole, int? callerVillageId, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepo.GetStudentByIdAsync(request.StudentId, cancellationToken);
        if (student is null)
            return null;

        if (callerRole == AppRoles.Franchisee && student.Fvid != callerVillageId)
            throw new UnauthorizedAccessException("Cannot collect fees for another center's student.");

        var total = request.AdmissionRegFee + request.CautionDeposit + request.LumpsumFee +
                    request.Downpayment + request.InstallmentNo + request.OtherMaterial + request.LateFee;
        if (total <= 0)
            throw new ArgumentException("Total receipt amount must be greater than zero.");

        var grandTotal = total + request.SaleTax;
        var receiptId = await _feeRepo.CreateFeeReceiptAsync(request, total, grandTotal, cancellationToken);
        return (receiptId, total, grandTotal);
    }

    public async Task<StudentFeeSummaryDto?> GetStudentFeeSummaryAsync(
        long studentId,
        string callerRole,
        int? callerVillageId,
        long? callerStudentId,
        CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate && callerStudentId != studentId)
            return null;

        var student = await _studentRepo.GetStudentByIdAsync(studentId, cancellationToken);
        if (student is null)
            return null;

        if (callerRole == AppRoles.Franchisee && student.Fvid != callerVillageId)
            return null;

        var receipts = await _feeRepo.GetFeeReceiptsAsync(null, studentId, cancellationToken);
        var plans = await _feeRepo.GetFeePlansAsync(null, studentId, cancellationToken);

        var totalFee = ParseMoney(student.TotalFee);
        var downPayment = ParseMoney(student.DownPaymentPaid);
        var receiptsPaid = receipts.Sum(r => (decimal)r.Total);

        // Legacy formula from Admin/FeeReciptcollection.aspx.cs line 83
        var due = Math.Max(0m, totalFee - (downPayment + receiptsPaid));
        var fine = CalculateMonthlyLateFine(plans, receipts, DateTimeOffset.UtcNow);

        return new StudentFeeSummaryDto(
            student.StudentId,
            student.CandidateName,
            student.RollNo,
            totalFee,
            downPayment,
            receiptsPaid,
            due,
            fine,
            receipts,
            plans);
    }

    /// <summary>
    /// Legacy late fine calculation preserved from App_Code/DataAccess.cs lines 31-64 (Rs. 50/day if unpaid in current month).
    /// </summary>
    public static decimal CalculateMonthlyLateFine(
        IReadOnlyList<FeePaymentPlanEntity> plans,
        IReadOnlyList<FeeReceiptEntity> receipts,
        DateTimeOffset nowUtc)
    {
        var currentMonthPlan = plans.FirstOrDefault(p =>
            p.FeeDate.HasValue && p.FeeDate.Value.Year == nowUtc.Year && p.FeeDate.Value.Month == nowUtc.Month);
        if (currentMonthPlan?.FeeDate is null)
            return 0m;

        var paidThisMonth = receipts.Any(r =>
            r.Date1.HasValue && r.Date1.Value.Year == nowUtc.Year && r.Date1.Value.Month == nowUtc.Month);
        if (paidThisMonth)
            return 0m;

        var daysLate = (int)(nowUtc.Date - currentMonthPlan.FeeDate.Value.Date).TotalDays;
        return daysLate > 0 ? daysLate * 50m : 0m;
    }

    private static decimal ParseMoney(string? raw)
        => decimal.TryParse(raw?.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0m;
}

public interface IFranchiseeWalletService
{
    Task<IReadOnlyList<FranchiseeAccountEntity>> GetFranchiseesAsync(CancellationToken cancellationToken = default);
    Task<bool> SetFranchiseeStatusAsync(int franchiseeId, bool isActive, CancellationToken cancellationToken = default);
    Task<FranchiseeCourseFeeEntity?> GetCourseFeesAsync(int franchiseeId, CancellationToken cancellationToken = default);
    Task SaveCourseFeesAsync(int franchiseeId, FranchiseeCourseFeeRequest request, CancellationToken cancellationToken = default);
    Task<long> GetWalletBalanceAsync(int franchiseeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WalletLedgerEntryEntity>> GetWalletLedgerAsync(string callerRole, int? callerFranchiseeId, int? requestedFranchiseeId, CancellationToken cancellationToken = default);
    Task<int> RechargeWalletAsync(WalletTransactionRequest request, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string? Error, int? EntryId)> DeductWalletAsync(WalletTransactionRequest request, CancellationToken cancellationToken = default);
}

public sealed class FranchiseeWalletService : IFranchiseeWalletService
{
    private readonly IFranchiseeWalletRepository _repository;

    public FranchiseeWalletService(IFranchiseeWalletRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<FranchiseeAccountEntity>> GetFranchiseesAsync(CancellationToken cancellationToken = default)
        => _repository.GetFranchiseesAsync(cancellationToken);

    public Task<bool> SetFranchiseeStatusAsync(int franchiseeId, bool isActive, CancellationToken cancellationToken = default)
        => _repository.SetFranchiseeStatusAsync(franchiseeId, isActive, cancellationToken);

    public Task<FranchiseeCourseFeeEntity?> GetCourseFeesAsync(int franchiseeId, CancellationToken cancellationToken = default)
        => _repository.GetCourseFeesAsync(franchiseeId, cancellationToken);

    public Task SaveCourseFeesAsync(int franchiseeId, FranchiseeCourseFeeRequest request, CancellationToken cancellationToken = default)
        => _repository.SaveCourseFeesAsync(franchiseeId, request, cancellationToken);

    public Task<long> GetWalletBalanceAsync(int franchiseeId, CancellationToken cancellationToken = default)
        => _repository.GetWalletBalanceAsync(franchiseeId, cancellationToken);

    public Task<IReadOnlyList<WalletLedgerEntryEntity>> GetWalletLedgerAsync(string callerRole, int? callerFranchiseeId, int? requestedFranchiseeId, CancellationToken cancellationToken = default)
    {
        var filterId = callerRole == AppRoles.Franchisee ? callerFranchiseeId ?? -1 : requestedFranchiseeId;
        return _repository.GetWalletLedgerAsync(filterId, cancellationToken);
    }

    public Task<int> RechargeWalletAsync(WalletTransactionRequest request, CancellationToken cancellationToken = default)
        => _repository.AddWalletCreditAsync(request.FranchiseeId, request.Amount, request.Remark.Trim(), isActive: true, cancellationToken);

    public async Task<(bool Succeeded, string? Error, int? EntryId)> DeductWalletAsync(WalletTransactionRequest request, CancellationToken cancellationToken = default)
    {
        var balance = await _repository.GetWalletBalanceAsync(request.FranchiseeId, cancellationToken);
        if (balance < request.Amount)
        {
            return (false, $"Insufficient wallet balance (Available: Rs. {balance}, Required: Rs. {request.Amount}).", null);
        }

        var id = await _repository.AddWalletDebitAsync(request.FranchiseeId, request.Amount, request.StudentId, request.Remark.Trim(), cancellationToken);
        return (true, null, id);
    }
}

public interface IPaymentVerificationService
{
    bool VerifyRazorpaySignature(string orderId, string paymentId, string signature);
    bool VerifyPhonePeChecksum(string base64Response, string xVerifyHeader);
}

public sealed class PaymentVerificationService : IPaymentVerificationService
{
    private readonly PaymentGatewaySettings _settings;

    public PaymentVerificationService(IOptions<PaymentGatewaySettings> options)
    {
        _settings = options.Value;
    }

    public bool VerifyRazorpaySignature(string orderId, string paymentId, string signature)
    {
        if (string.IsNullOrWhiteSpace(_settings.RazorpayKeySecret) ||
            string.IsNullOrWhiteSpace(orderId) ||
            string.IsNullOrWhiteSpace(paymentId) ||
            string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        var payload = $"{orderId}|{paymentId}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.RazorpayKeySecret));
        var computed = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        var left = Encoding.UTF8.GetBytes(computed);
        var right = Encoding.UTF8.GetBytes(signature.Trim().ToLowerInvariant());
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }

    public bool VerifyPhonePeChecksum(string base64Response, string xVerifyHeader)
    {
        if (string.IsNullOrWhiteSpace(_settings.PhonePeSaltKey) ||
            string.IsNullOrWhiteSpace(base64Response) ||
            string.IsNullOrWhiteSpace(xVerifyHeader))
        {
            return false;
        }

        var raw = $"{base64Response}{_settings.PhonePeSaltKey}";
        var hashHex = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();
        var expected = $"{hashHex}###{_settings.PhonePeSaltIndex}";
        var left = Encoding.UTF8.GetBytes(expected);
        var right = Encoding.UTF8.GetBytes(xVerifyHeader.Trim());
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }
}
