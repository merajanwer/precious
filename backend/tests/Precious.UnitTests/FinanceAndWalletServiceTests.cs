using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;
using Xunit;

namespace Precious.UnitTests;

public sealed class FinanceAndWalletServiceTests
{
    [Fact]
    public async Task GetStudentFeeSummary_ComputesExactDueAndLateFine()
    {
        var feeRepo = new InMemoryFeeRepo();
        var studentRepo = new StubStudentRepo();
        feeRepo.Plans.Add(new FeePaymentPlanEntity
        {
            FfpId = 1,
            StudentId = 1,
            FeeInstallment = "1500",
            FeeDate = DateTimeOffset.UtcNow.AddDays(-3)
        });
        feeRepo.Receipts.Add(new FeeReceiptEntity
        {
            FeeReceiptId = 10,
            StudentId = 1,
            Total = 1500,
            Date1 = DateTimeOffset.UtcNow.AddMonths(-1)
        });

        var sut = new FeeAndVoucherService(feeRepo, studentRepo);
        var summary = await sut.GetStudentFeeSummaryAsync(1, AppRoles.Student, null, callerStudentId: 1);

        Assert.NotNull(summary);
        Assert.Equal(12000m, summary!.TotalCourseFee);
        Assert.Equal(3000m, summary.DownPaymentPaid);
        Assert.Equal(1500m, summary.TotalReceiptsPaid);
        Assert.Equal(7500m, summary.DueAmount);
        Assert.Equal(150m, summary.EstimatedCurrentMonthFine);
    }

    [Fact]
    public async Task WalletDeduct_RejectsWhenBalanceInsufficient()
    {
        var walletRepo = new InMemoryWalletRepo { Balance = 400 };
        var sut = new FranchiseeWalletService(walletRepo);

        var fail = await sut.DeductWalletAsync(new WalletTransactionRequest
        {
            FranchiseeId = 2,
            Amount = 500,
            Remark = "Certificate Fee"
        });

        Assert.False(fail.Succeeded);
        Assert.Contains("Insufficient", fail.Error!);

        var ok = await sut.DeductWalletAsync(new WalletTransactionRequest
        {
            FranchiseeId = 2,
            Amount = 300,
            Remark = "Admit Fee"
        });
        Assert.True(ok.Succeeded);
    }

    [Fact]
    public void PaymentVerification_ValidatesRazorpayHmacAndPhonePeChecksum()
    {
        var settings = Options.Create(new PaymentGatewaySettings
        {
            RazorpayKeySecret = "rzp_test_secret_123",
            PhonePeSaltKey = "phonepe_salt_key_123",
            PhonePeSaltIndex = "1"
        });
        var sut = new PaymentVerificationService(settings);

        const string orderId = "order_ABC";
        const string paymentId = "pay_XYZ";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes("rzp_test_secret_123"));
        var validSig = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{orderId}|{paymentId}"))).ToLowerInvariant();

        Assert.True(sut.VerifyRazorpaySignature(orderId, paymentId, validSig));
        Assert.False(sut.VerifyRazorpaySignature(orderId, paymentId, "tampered_sig"));

        const string payload = "eyJzdWNjZXNzIjp0cnVlfQ==";
        var hashHex = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{payload}phonepe_salt_key_123"))).ToLowerInvariant();
        var validHeader = $"{hashHex}###1";

        Assert.True(sut.VerifyPhonePeChecksum(payload, validHeader));
        Assert.False(sut.VerifyPhonePeChecksum(payload, "bad###1"));
    }

    private sealed class InMemoryFeeRepo : IFeeAndVoucherRepository
    {
        public List<FeePaymentPlanEntity> Plans { get; } = [];
        public List<FeeReceiptEntity> Receipts { get; } = [];

        public Task<IReadOnlyList<AccountHeadEntity>> GetAccountHeadsAsync(int? fid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<AccountHeadEntity>>([]);
        public Task<long> CreateAccountHeadAsync(string name, int? fid, CancellationToken cancellationToken = default) => Task.FromResult(1L);
        public Task<IReadOnlyList<ExpenseVoucherEntity>> GetExpenseVouchersAsync(int? fid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ExpenseVoucherEntity>>([]);
        public Task<long> CreateExpenseVoucherAsync(CreateExpenseVoucherRequest request, int? fid, CancellationToken cancellationToken = default) => Task.FromResult(1L);
        public Task<IReadOnlyList<FeePaymentPlanEntity>> GetFeePlansAsync(int? centerVillageId, long? studentId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<FeePaymentPlanEntity>>(Plans);
        public Task<long> CreateFeePlanAsync(CreateFeePlanRequest request, CancellationToken cancellationToken = default) => Task.FromResult(1L);
        public Task<IReadOnlyList<FeeReceiptEntity>> GetFeeReceiptsAsync(int? centerVillageId, long? studentId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<FeeReceiptEntity>>(Receipts);
        public Task<long> CreateFeeReceiptAsync(CreateFeeReceiptRequest request, long total, decimal grandTotal, CancellationToken cancellationToken = default) => Task.FromResult(1L);
    }

    private sealed class StubStudentRepo : IStudentRepository
    {
        private readonly StudentDetailRecord _student = new()
        {
            StudentId = 1,
            CandidateName = "Aarav",
            RollNo = "PC/UP/001",
            TotalFee = "12000",
            DownPaymentPaid = "3000",
            Fvid = 1
        };
        public Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(StudentFilterQuery query, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<StudentSummaryRecord>>([]);
        public Task<StudentDetailRecord?> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult<StudentDetailRecord?>(studentId == 1 ? _student : null);
        public Task<long> GetNextStudentSequenceAsync(CancellationToken cancellationToken = default) => Task.FromResult(2L);
        public Task<long> CreateStudentAsync(UpsertStudentRequest request, string courseName, string formNo, string rollNo, string serialNo, string passwordHash, bool isShow, CancellationToken cancellationToken = default)
            => Task.FromResult(2L);
        public Task<bool> UpdateStudentAsync(long studentId, UpsertStudentRequest request, string courseName, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> DeleteStudentAsync(long studentId, CancellationToken cancellationToken = default) => Task.FromResult(true);
    }

    private sealed class InMemoryWalletRepo : IFranchiseeWalletRepository
    {
        public long Balance { get; set; }
        public Task<IReadOnlyList<FranchiseeAccountEntity>> GetFranchiseesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<FranchiseeAccountEntity>>([]);
        public Task<bool> SetFranchiseeStatusAsync(int franchiseeId, bool isActive, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<FranchiseeCourseFeeEntity?> GetCourseFeesAsync(int franchiseeId, CancellationToken cancellationToken = default) => Task.FromResult<FranchiseeCourseFeeEntity?>(null);
        public Task SaveCourseFeesAsync(int franchiseeId, FranchiseeCourseFeeRequest request, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<long> GetWalletBalanceAsync(int franchiseeId, CancellationToken cancellationToken = default) => Task.FromResult(Balance);
        public Task<IReadOnlyList<WalletLedgerEntryEntity>> GetWalletLedgerAsync(int? franchiseeId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<WalletLedgerEntryEntity>>([]);
        public Task<int> AddWalletCreditAsync(int franchiseeId, long amount, string remark, bool isActive, CancellationToken cancellationToken = default)
        {
            Balance += amount;
            return Task.FromResult(1);
        }
        public Task<int> AddWalletDebitAsync(int franchiseeId, long amount, long? studentId, string remark, CancellationToken cancellationToken = default)
        {
            Balance -= amount;
            return Task.FromResult(2);
        }
    }
}
