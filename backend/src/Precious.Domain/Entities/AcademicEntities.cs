namespace Precious.Domain.Entities;

public sealed class PaperEntity
{
    public int Pid { get; set; }
    public string PaperName { get; set; } = string.Empty;
    public DateTimeOffset? AddedDate { get; set; }
    public int? Time { get; set; }
    public int? NoOfQuestion { get; set; }
    public int? Orders { get; set; }
    public int? Orders1 { get; set; }
    public DateTimeOffset? ExamDate { get; set; }
    public string? ExamTime { get; set; }
}

public sealed class CoursePaperMappingEntity
{
    public int Mid { get; set; }
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int Pid { get; set; }
    public string PaperName { get; set; } = string.Empty;
    public int? Time { get; set; }
    public int? Orders { get; set; }
    public DateTimeOffset? ExamDate { get; set; }
    public string? ExamTime { get; set; }
}

public sealed class StudentSummaryRecord
{
    public long StudentId { get; set; }
    public string FormNo { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string StudentHomeNo { get; set; } = string.Empty;
    public string CourseEnrolled { get; set; } = string.Empty;
    public int? CourseId { get; set; }
    public string PeriodFromTo { get; set; } = string.Empty;
    public string TotalFee { get; set; } = string.Empty;
    public int? Fvid { get; set; }
    public string? CenterName { get; set; }
    public bool IsShow { get; set; }
    public bool IsAdmit { get; set; }
    public bool IsProjectShow { get; set; }
    public DateTimeOffset? AdmissionDate { get; set; }
}

public sealed class StudentDetailRecord
{
    public long StudentId { get; set; }
    public string FormNo { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string MotherName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Religion { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PermanentAddress { get; set; } = string.Empty;
    public string PostalAddress { get; set; } = string.Empty;
    public string StudentHomeNo { get; set; } = string.Empty;
    public string FatherMob { get; set; } = string.Empty;
    public string EducationalQualification { get; set; } = string.Empty;
    public string ComputerSkills { get; set; } = string.Empty;
    public string HighSchoolYear { get; set; } = string.Empty;
    public string InterYear { get; set; } = string.Empty;
    public int? CourseId { get; set; }
    public string CourseEnrolled { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public string NoOfMonths { get; set; } = string.Empty;
    public string PeriodFromTo { get; set; } = string.Empty;
    public string TotalFee { get; set; } = string.Empty;
    public string RegFeePaid { get; set; } = string.Empty;
    public string DownPaymentPaid { get; set; } = string.Empty;
    public string NoOfInstallments { get; set; } = string.Empty;
    public string MonthlyInstallment { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public int? VillageId { get; set; }
    public int? Fid { get; set; }
    public int? Fcid { get; set; }
    public int? Fvid { get; set; }
    public string? CenterName { get; set; }
    public string? CityName { get; set; }
    public string? StateName { get; set; }
    public bool IsShow { get; set; }
    public bool IsAdmit { get; set; }
    public bool IsProjectShow { get; set; }
    public DateTimeOffset? AdmissionDate { get; set; }
}
