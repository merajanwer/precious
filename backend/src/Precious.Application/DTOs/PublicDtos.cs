using System.ComponentModel.DataAnnotations;

namespace Precious.Application.DTOs;

public sealed record CourseCatalogDto(
    int CourseId,
    string CourseName,
    string CourseFullName,
    int? Price,
    string? Semester,
    int? NoOfMonths);

public sealed record StudentVerificationDto(
    long StudentId,
    string FormNo,
    string RollNo,
    string CandidateName,
    string FatherName,
    string DateOfBirth,
    string CourseName,
    string PeriodFromTo,
    bool IsVerified,
    bool IsAdmitEligible,
    bool IsProjectSubmitted,
    string StatusMessage);

public sealed record PublicResultDto(
    long ResultId,
    long StudentId,
    string RollNo,
    string CandidateName,
    string FatherName,
    string CourseName,
    string PeriodFromTo,
    int? Total,
    decimal? Percentage,
    string? Divisions,
    bool IsProjectSubmitted);

public sealed record HardwareStatusDto(
    int Id,
    DateTime Date,
    string Hid,
    string CustomerName,
    string ProductItemName,
    string Problem,
    decimal AmountCharged,
    decimal AmountReceived,
    decimal DueAmount,
    string ProductStatus,
    string WarrantyStatus,
    DateTime? DeliveryDate,
    string? Remark);

public sealed class CreatePublicEnquiryRequest
{
    [Required]
    [MaxLength(50)]
    public string CandidateName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Contact { get; set; } = string.Empty;

    [MaxLength(100)]
    public string FullAddress { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Qualification { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ParentOccupation { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Course { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Media { get; set; } = "Website";

    [MaxLength(100)]
    public string Remark { get; set; } = string.Empty;
}

public sealed class UpdateEnquiryFollowUpRequest
{
    [MaxLength(200)]
    public string? Follow1 { get; set; }
    [MaxLength(15)]
    public string? Date1 { get; set; }
    [MaxLength(200)]
    public string? Follow2 { get; set; }
    [MaxLength(15)]
    public string? Date2 { get; set; }
    [MaxLength(200)]
    public string? Follow3 { get; set; }
    [MaxLength(15)]
    public string? Date3 { get; set; }
}

public sealed class CreateFranchiseeApplicationRequest
{
    [Required]
    [MaxLength(500)]
    public string FranchiseName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string InstituteName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string MobileNo { get; set; } = string.Empty;

    [MaxLength(200)]
    public string AlternateMobile { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string FatherName { get; set; } = string.Empty;

    [Required]
    [MaxLength(1500)]
    public string OfficeAddress { get; set; } = string.Empty;

    [MaxLength(1500)]
    public string HomeAddress { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int StateId { get; set; }

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }

    [Range(1, int.MaxValue)]
    public int VillageId { get; set; }

    [MaxLength(500)]
    public string LastQualification { get; set; } = string.Empty;

    [MaxLength(500)]
    public string TechnicalQualification { get; set; } = string.Empty;

    [MaxLength(500)]
    public string NoOfComputers { get; set; } = string.Empty;

    [MaxLength(500)]
    public string NoOfClassRoom { get; set; } = string.Empty;

    [MaxLength(500)]
    public string NoOfLabRoom { get; set; } = string.Empty;

    public int? NoOfEmployees { get; set; }
    public bool DirectorCabin { get; set; }
    public bool CounselorCabin { get; set; }
    public bool WaterTap { get; set; }
    public bool ToiletUrinary { get; set; }
}

public sealed class UpsertMetaTagRequest
{
    [Required]
    [MaxLength(200)]
    public string Page { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Descriptions { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Keywords { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Author { get; set; } = "Precious Computer";

    [MaxLength(2000)]
    public string Copyright { get; set; } = "Precious Computer";

    [MaxLength(2000)]
    public string Robots { get; set; } = "index,follow";

    [MaxLength(2000)]
    public string GoogleSiteVerification { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string MsValidate { get; set; } = string.Empty;
}
