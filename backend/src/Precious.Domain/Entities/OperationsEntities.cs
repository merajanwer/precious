namespace Precious.Domain.Entities;

public sealed class StockBookEntity
{
    public int Id { get; set; }
    public string BookName { get; set; } = string.Empty;
    public string Description1 { get; set; } = string.Empty;
    public long Balance { get; set; }
    public int? Fid { get; set; }
    public DateTimeOffset? AddedDate { get; set; }
    public bool IsActive { get; set; }
}

public sealed class StockIssueEntity
{
    public int Id { get; set; }
    public DateTimeOffset? Date1 { get; set; }
    public long? StudentId { get; set; }
    public string? StudentName { get; set; }
    public long IssuedQty { get; set; }
    public string RemarkIfAny { get; set; } = string.Empty;
    public int? Fid { get; set; }
    public int Bid { get; set; }
    public string? BookName { get; set; }
}

public sealed class StockReceiveEntity
{
    public long Id { get; set; }
    public DateTimeOffset? Date1 { get; set; }
    public int ReceivedQty { get; set; }
    public string RemarkAny { get; set; } = string.Empty;
    public int? Fid { get; set; }
    public int Bid { get; set; }
    public string? BookName { get; set; }
}

public sealed class EmployeeEntity
{
    public long Id { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string FathersName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string CompleteAddress { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public string SalaryPerMonth { get; set; } = string.Empty;
    public string JobType { get; set; } = string.Empty;
    public DateTimeOffset? DateOfJoining { get; set; }
    public bool IsActive { get; set; }
    public int? Vid { get; set; }
}

public sealed class EmployeeSalaryEntity
{
    public int Id { get; set; }
    public long EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public long BasicSalary { get; set; }
    public long Hra { get; set; }
    public long Da { get; set; }
    public long Ta { get; set; }
    public long AbsCut { get; set; }
    public long BonusPay { get; set; }
    public long ConveyanceAllowance { get; set; }
    public long MedicalAllowance { get; set; }
    public long PfDeduction { get; set; }
    public long FoodingAllowance { get; set; }
    public long Tax { get; set; }
    public long GrossPay { get; set; }
    public string PaymentMode { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public DateTimeOffset? AddedDate { get; set; }
}

public sealed class TelecallingEntity
{
    public int Id { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string CourseOffered { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public string? CallingDate1 { get; set; }
    public string? Response1 { get; set; }
    public string? CallingDate2 { get; set; }
    public string? Response2 { get; set; }
    public string? CallingDate3 { get; set; }
    public string? Response3 { get; set; }
    public string? CounslerRemark { get; set; }
}

public sealed class SeminarEntity
{
    public long SeminarId { get; set; }
    public string SeminarDate { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string ContactNo { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string InterestedIn { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
}

public sealed class LearnWithEarnEntity
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string NameOfCandidate { get; set; } = string.Empty;
    public string FathersName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public DateTimeOffset? DateOfJoining { get; set; }
    public string Remarks { get; set; } = string.Empty;
}

public sealed class PlacementEntity
{
    public int Id { get; set; }
    public long? StudentId { get; set; }
    public string? CandidateName { get; set; }
    public string? RollNo { get; set; }
    public DateTimeOffset? DateOfJoining { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string WorkedInPost { get; set; } = string.Empty;
    public int SalaryAnnum { get; set; }
    public string RemarkIfAny { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class ComplainQueryEntity
{
    public int Id { get; set; }
    public string ComplainQueryName { get; set; } = string.Empty;
    public string ComplainType { get; set; } = string.Empty;
    public DateTimeOffset? AddedDate { get; set; }
    public bool IsActive { get; set; }
    public long? StudentId { get; set; }
    public string? StudentName { get; set; }
    public int? FranchiseeId { get; set; }
    public string? FranchiseName { get; set; }
}
