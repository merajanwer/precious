using System.ComponentModel.DataAnnotations;

namespace Precious.Application.DTOs;

public sealed class CreateStockBookRequest
{
    [Required]
    [MaxLength(50)]
    public string BookName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Description1 { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public long InitialBalance { get; set; }
}

public sealed class StockReceiveRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, 100000)]
    public int ReceivedQty { get; set; }

    [MaxLength(100)]
    public string RemarkAny { get; set; } = string.Empty;
}

public sealed class StockIssueRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    public long? StudentId { get; set; }

    [Range(1, 100000)]
    public int IssuedQty { get; set; }

    [MaxLength(100)]
    public string RemarkIfAny { get; set; } = string.Empty;
}

public sealed class UpsertEmployeeRequest
{
    [Required]
    [MaxLength(500)]
    public string EmployeeNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string EmployeeName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string FathersName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DateOfBirth { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string CompleteAddress { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ContactNumber { get; set; } = string.Empty;

    [MaxLength(200)]
    public string EmailId { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Designation { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string SalaryPerMonth { get; set; } = string.Empty;

    [MaxLength(100)]
    public string JobType { get; set; } = "Full-Time";

    public DateTimeOffset? DateOfJoining { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class PayEmployeeSalaryRequest
{
    [Range(1, long.MaxValue)]
    public long EmployeeId { get; set; }

    [Range(0, 10000000)]
    public long BasicSalary { get; set; }
    [Range(0, 10000000)]
    public long Hra { get; set; }
    [Range(0, 10000000)]
    public long Da { get; set; }
    [Range(0, 10000000)]
    public long Ta { get; set; }
    [Range(0, 10000000)]
    public long BonusPay { get; set; }
    [Range(0, 10000000)]
    public long ConveyanceAllowance { get; set; }
    [Range(0, 10000000)]
    public long MedicalAllowance { get; set; }
    [Range(0, 10000000)]
    public long FoodingAllowance { get; set; }
    [Range(0, 10000000)]
    public long AbsCut { get; set; }
    [Range(0, 10000000)]
    public long PfDeduction { get; set; }
    [Range(0, 10000000)]
    public long Tax { get; set; }

    [Required]
    [MaxLength(200)]
    public string PaymentMode { get; set; } = "Bank Transfer";

    [MaxLength(1000)]
    public string Remark { get; set; } = string.Empty;
}

public sealed class UpsertTelecallingRequest
{
    [Required]
    [MaxLength(500)]
    public string CandidateName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Qualification { get; set; } = string.Empty;

    [MaxLength(500)]
    public string CourseOffered { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ContactNo { get; set; } = string.Empty;

    public string? CallingDate1 { get; set; }
    public string? Response1 { get; set; }
    public string? CallingDate2 { get; set; }
    public string? Response2 { get; set; }
    public string? CallingDate3 { get; set; }
    public string? Response3 { get; set; }
    public string? CounslerRemark { get; set; }
}

public sealed class CreateSeminarRequest
{
    [Required]
    [MaxLength(100)]
    public string SeminarDate { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string SchoolName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string CandidateName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string ContactNo { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Qualification { get; set; } = string.Empty;
    [MaxLength(100)]
    public string InterestedIn { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Remark { get; set; } = string.Empty;
}

public sealed class CreateLwesRequest
{
    [Required]
    [MaxLength(500)]
    public string NameOfCandidate { get; set; } = string.Empty;
    [MaxLength(500)]
    public string FathersName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    public string MobileNumber { get; set; } = string.Empty;
    [MaxLength(500)]
    public string EmailId { get; set; } = string.Empty;
    [MaxLength(200)]
    public string State { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string Remarks { get; set; } = string.Empty;
}

public sealed class CreateHardwareTicketRequest
{
    [Required]
    [MaxLength(500)]
    public string CustomerName { get; set; } = string.Empty;
    [Required]
    [MaxLength(500)]
    public string MobileNo { get; set; } = string.Empty;
    [Required]
    [MaxLength(500)]
    public string ProductItemName { get; set; } = string.Empty;
    [Required]
    [MaxLength(500)]
    public string Problem { get; set; } = string.Empty;
    [Range(0, 1000000)]
    public decimal AmountCharged { get; set; }
    [Range(0, 1000000)]
    public decimal AmountReceived { get; set; }
    [Required]
    [MaxLength(500)]
    public string ProductStatus { get; set; } = "In Progress";
    [Required]
    [MaxLength(500)]
    public string WarrantyStatus { get; set; } = "Out of Warranty";
    [MaxLength(500)]
    public string? Remark { get; set; }
}

public sealed class CreatePlacementRequest
{
    [Range(1, long.MaxValue)]
    public long StudentId { get; set; }
    [Required]
    [MaxLength(500)]
    public string CompanyName { get; set; } = string.Empty;
    [Required]
    [MaxLength(500)]
    public string WorkedInPost { get; set; } = string.Empty;
    [Range(0, 50000000)]
    public int SalaryAnnum { get; set; }
    public DateTimeOffset? DateOfJoining { get; set; }
    [MaxLength(1000)]
    public string RemarkIfAny { get; set; } = string.Empty;
}

public sealed class CreateComplainQueryRequest
{
    [Required]
    [MaxLength(2000)]
    public string ComplainQueryName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ComplainType { get; set; } = "Complaint";
}
