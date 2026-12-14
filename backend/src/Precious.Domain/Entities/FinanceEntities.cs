namespace Precious.Domain.Entities;

public sealed class AccountHeadEntity
{
    public long AccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Fid { get; set; }
}

public sealed class ExpenseVoucherEntity
{
    public long VoucherNo { get; set; }
    public DateTimeOffset? Date1 { get; set; }
    public long PaidRs { get; set; }
    public string PayBy { get; set; } = string.Empty;
    public string RsInword { get; set; } = string.Empty;
    public string Narration { get; set; } = string.Empty;
    public int? Fid { get; set; }
    public long? AccountHeadId { get; set; }
    public string? AccountHeadName { get; set; }
}

public sealed class FeePaymentPlanEntity
{
    public long FfpId { get; set; }
    public long StudentId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string FeeInstallment { get; set; } = string.Empty;
    public DateTimeOffset? FeeDate { get; set; }
}

public sealed class FeeReceiptEntity
{
    public long FeeReceiptId { get; set; }
    public long StudentId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string CashCheque { get; set; } = string.Empty;
    public DateTimeOffset? Date1 { get; set; }
    public DateTimeOffset? FeesMonth { get; set; }
    public long AdmissionRegFee { get; set; }
    public long CautionDeposit { get; set; }
    public long LumpsumFee { get; set; }
    public long Downpayment { get; set; }
    public long InstallmentNo { get; set; }
    public long OtherMaterial { get; set; }
    public long LateFee { get; set; }
    public long Total { get; set; }
    public decimal SaleTax { get; set; }
    public decimal GrandTotal { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public sealed class FranchiseeAccountEntity
{
    public int Id { get; set; }
    public string FranchiseeCode { get; set; } = string.Empty;
    public string FranchiseName { get; set; } = string.Empty;
    public string InstituteName { get; set; } = string.Empty;
    public string MobileNo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = "Franchisee";
    public bool IsActive { get; set; }
    public int? VillageId { get; set; }
    public string? VillageName { get; set; }
    public string? CityName { get; set; }
    public string? StateName { get; set; }
    public long WalletBalance { get; set; }
}

public sealed class FranchiseeCourseFeeEntity
{
    public int Id { get; set; }
    public int FranchiseeId { get; set; }
    public long ThreeMonths { get; set; }
    public long SixMonths { get; set; }
    public long NineMonths { get; set; }
    public long TwelveMonth { get; set; }
    public long FifteenMonths { get; set; }
    public long EighteenMonths { get; set; }
    public string? Remark { get; set; }
    public DateTimeOffset? AddedDate { get; set; }
}

public sealed class WalletLedgerEntryEntity
{
    public int Id { get; set; }
    public int FranchiseeId { get; set; }
    public string? FranchiseName { get; set; }
    public long? WalletAmount { get; set; }
    public long? DeductAmount { get; set; }
    public long? StudentId { get; set; }
    public string? StudentName { get; set; }
    public string? Remark { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? AddedDate { get; set; }
}
