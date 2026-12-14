using System.ComponentModel.DataAnnotations;

namespace Precious.Application.DTOs;

public sealed class UpsertCourseRequest
{
    [Required]
    [MaxLength(200)]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string CourseFullName { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public int? Price { get; set; }

    [MaxLength(500)]
    public string? Semester { get; set; }

    [Range(1, 120)]
    public int? NoOfMonths { get; set; }
}

public sealed class UpsertPaperRequest
{
    [Required]
    [MaxLength(1000)]
    public string PaperName { get; set; } = string.Empty;

    [Range(0, 600)]
    public int? Time { get; set; }

    [Range(0, 500)]
    public int? NoOfQuestion { get; set; }

    [Range(0, 1000)]
    public int? Orders { get; set; }

    public DateTimeOffset? ExamDate { get; set; }

    [MaxLength(200)]
    public string? ExamTime { get; set; }
}

public sealed class MapCoursePapersRequest
{
    [Required]
    public List<int> PaperIds { get; set; } = [];
}

public sealed class UpsertStudentRequest
{
    [Required]
    [MaxLength(50)]
    public string CandidateName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string FatherName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string MotherName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string DateOfBirth { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Gender { get; set; } = "Male";

    [MaxLength(50)]
    public string Religion { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Category { get; set; } = "General";

    [MaxLength(80)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string PermanentAddress { get; set; } = string.Empty;

    [MaxLength(100)]
    public string PostalAddress { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string StudentHomeNo { get; set; } = string.Empty;

    [MaxLength(15)]
    public string FatherMob { get; set; } = string.Empty;

    [MaxLength(100)]
    public string EducationalQualification { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ComputerSkills { get; set; } = string.Empty;

    [MaxLength(100)]
    public string HighSchoolYear { get; set; } = string.Empty;

    [MaxLength(100)]
    public string InterYear { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }

    [MaxLength(500)]
    public string Semester { get; set; } = string.Empty;

    [MaxLength(50)]
    public string NoOfMonths { get; set; } = string.Empty;

    [MaxLength(500)]
    public string PeriodFromTo { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TotalFee { get; set; } = string.Empty;

    [MaxLength(50)]
    public string RegFeePaid { get; set; } = string.Empty;

    [MaxLength(50)]
    public string DownPaymentPaid { get; set; } = string.Empty;

    [MaxLength(50)]
    public string NoOfInstallments { get; set; } = string.Empty;

    [MaxLength(50)]
    public string MonthlyInstallment { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Remark { get; set; } = string.Empty;

    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public int? VillageId { get; set; }

    // Center / Franchisee geography identifiers
    public int? Fid { get; set; }
    public int? Fcid { get; set; }
    public int? Fvid { get; set; }

    public string? CustomRollNo { get; set; }
}

public sealed record CreateStudentResponse(
    long StudentId,
    string FormNo,
    string RollNo,
    string SerialNo,
    string InitialPassword,
    bool IsVerified);

public sealed class StudentFilterQuery
{
    public string? Search { get; set; }
    public int? CourseId { get; set; }
    public int? CenterVillageId { get; set; }
    public bool? IsVerified { get; set; }
}
