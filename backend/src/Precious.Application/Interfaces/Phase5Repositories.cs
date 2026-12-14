using Precious.Application.DTOs;
using Precious.Domain.Entities;

namespace Precious.Application.Interfaces;

public interface IFeeAndVoucherRepository
{
    Task<IReadOnlyList<AccountHeadEntity>> GetAccountHeadsAsync(int? fid, CancellationToken cancellationToken = default);
    Task<long> CreateAccountHeadAsync(string name, int? fid, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExpenseVoucherEntity>> GetExpenseVouchersAsync(int? fid, CancellationToken cancellationToken = default);
    Task<long> CreateExpenseVoucherAsync(CreateExpenseVoucherRequest request, int? fid, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeePaymentPlanEntity>> GetFeePlansAsync(int? centerVillageId, long? studentId, CancellationToken cancellationToken = default);
    Task<long> CreateFeePlanAsync(CreateFeePlanRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeeReceiptEntity>> GetFeeReceiptsAsync(int? centerVillageId, long? studentId, CancellationToken cancellationToken = default);
    Task<long> CreateFeeReceiptAsync(CreateFeeReceiptRequest request, long total, decimal grandTotal, CancellationToken cancellationToken = default);
}

public interface IFranchiseeWalletRepository
{
    Task<IReadOnlyList<FranchiseeAccountEntity>> GetFranchiseesAsync(CancellationToken cancellationToken = default);
    Task<bool> SetFranchiseeStatusAsync(int franchiseeId, bool isActive, CancellationToken cancellationToken = default);

    Task<FranchiseeCourseFeeEntity?> GetCourseFeesAsync(int franchiseeId, CancellationToken cancellationToken = default);
    Task SaveCourseFeesAsync(int franchiseeId, FranchiseeCourseFeeRequest request, CancellationToken cancellationToken = default);

    Task<long> GetWalletBalanceAsync(int franchiseeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WalletLedgerEntryEntity>> GetWalletLedgerAsync(int? franchiseeId, CancellationToken cancellationToken = default);
    Task<int> AddWalletCreditAsync(int franchiseeId, long amount, string remark, bool isActive, CancellationToken cancellationToken = default);
    Task<int> AddWalletDebitAsync(int franchiseeId, long amount, long? studentId, string remark, CancellationToken cancellationToken = default);
}
