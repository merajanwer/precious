using System.ComponentModel.DataAnnotations;
using Precious.Domain.Entities;

namespace Precious.Application.DTOs;

public sealed class CreateAccountHeadRequest
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}

public sealed class CreateExpenseVoucherRequest
{
    [Range(1, long.MaxValue)]
    public long PaidRs { get; set; }

    [Required]
    [MaxLength(50)]
    public string PayBy { get; set; } = "Cash";

    [Required]
    [MaxLength(50)]
    public string RsInword { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Narration { get; set; } = string.Empty;

    [Range(1, long.MaxValue)]
    public long AccountHeadId { get; set; }

    public DateTimeOffset? Date1 { get; set; }
}

public sealed class CreateFeePlanRequest
{
    [Range(1, long.MaxValue)]
    public long StudentId { get; set; }

    [Required]
    [MaxLength(5000)]
    public string FeeInstallment { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset FeeDate { get; set; }
}

public sealed class CreateFeeReceiptRequest
{
    [Range(1, long.MaxValue)]
    public long StudentId { get; set; }

    [Required]
    [MaxLength(30)]
    public string CashCheque { get; set; } = "Cash";

    public DateTimeOffset? Date1 { get; set; }
    public DateTimeOffset? FeesMonth { get; set; }

    [Range(0, 1000000)]
    public long AdmissionRegFee { get; set; }
    [Range(0, 1000000)]
    public long CautionDeposit { get; set; }
    [Range(0, 1000000)]
    public long LumpsumFee { get; set; }
    [Range(0, 1000000)]
    public long Downpayment { get; set; }
    [Range(0, 1000000)]
    public long InstallmentNo { get; set; }
    [Range(0, 1000000)]
    public long OtherMaterial { get; set; }
    [Range(0, 1000000)]
    public long LateFee { get; set; }

    [Range(0, 1000000)]
    public decimal SaleTax { get; set; }

    [MaxLength(1000)]
    public string Remark { get; set; } = string.Empty;
}

public sealed record StudentFeeSummaryDto(
    long StudentId,
    string CandidateName,
    string RollNo,
    decimal TotalCourseFee,
    decimal DownPaymentPaid,
    decimal TotalReceiptsPaid,
    decimal DueAmount,
    decimal EstimatedCurrentMonthFine,
    IReadOnlyList<FeeReceiptEntity> Receipts,
    IReadOnlyList<FeePaymentPlanEntity> Plans);

public sealed class FranchiseeCourseFeeRequest
{
    [Range(0, 1000000)]
    public long ThreeMonths { get; set; }
    [Range(0, 1000000)]
    public long SixMonths { get; set; }
    [Range(0, 1000000)]
    public long NineMonths { get; set; }
    [Range(0, 1000000)]
    public long TwelveMonth { get; set; }
    [Range(0, 1000000)]
    public long FifteenMonths { get; set; }
    [Range(0, 1000000)]
    public long EighteenMonths { get; set; }
    [MaxLength(1000)]
    public string Remark { get; set; } = string.Empty;
}

public sealed class WalletTransactionRequest
{
    [Range(1, int.MaxValue)]
    public int FranchiseeId { get; set; }

    [Range(1, 10000000)]
    public long Amount { get; set; }

    public long? StudentId { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Remark { get; set; } = string.Empty;
}

public sealed class RazorpayVerifyRequest
{
    [Required]
    public string OrderId { get; set; } = string.Empty;
    [Required]
    public string PaymentId { get; set; } = string.Empty;
    [Required]
    public string Signature { get; set; } = string.Empty;
    [Range(1, 10000000)]
    public long AmountInr { get; set; }
    public int? FranchiseeId { get; set; }
}

public sealed class PhonePeVerifyRequest
{
    [Required]
    public string Base64Response { get; set; } = string.Empty;
    [Required]
    public string XVerifyHeader { get; set; } = string.Empty;
    [Range(1, 10000000)]
    public long AmountInr { get; set; }
    public int? FranchiseeId { get; set; }
}

public sealed class PaymentGatewaySettings
{
    public const string SectionName = "PaymentGateways";
    public string RazorpayKeyId { get; set; } = string.Empty;
    public string RazorpayKeySecret { get; set; } = string.Empty;
    public string PhonePeMerchantId { get; set; } = string.Empty;
    public string PhonePeSaltKey { get; set; } = string.Empty;
    public string PhonePeSaltIndex { get; set; } = "1";
}
