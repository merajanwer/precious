namespace Precious.Domain.Entities;

public sealed class QuestionPaperEntity
{
    public long QuestId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Op1 { get; set; } = string.Empty;
    public string Op2 { get; set; } = string.Empty;
    public string? Op3 { get; set; }
    public string? Op4 { get; set; }
    public string RightAns { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTimeOffset? AddedDate { get; set; }
    public int? CourseId { get; set; }
    public string? CourseName { get; set; }
    public int? Pid { get; set; }
    public string? PaperName { get; set; }
    public string PaperOption { get; set; } = "4";
}

public sealed class BatchScheduleEntity
{
    public int BatchId { get; set; }
    public DateTimeOffset? SemesterExam { get; set; }
    public string ExamCentreCode { get; set; } = string.Empty;
    public DateTimeOffset? ExamStartDate { get; set; }
    public string ExamCenterAddress { get; set; } = string.Empty;
    public string Batch { get; set; } = string.Empty;
    public string ReportingTime { get; set; } = string.Empty;
    public string ExamDuration { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? FranchId { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}

public sealed class ExamFeeConfigEntity
{
    public int Id { get; set; }
    public int ModuleWiseFee { get; set; }
    public int PracticalModuleFee { get; set; }
    public int ExamFormProcessingFees { get; set; }
    public int LateFeesFine { get; set; }
    public DateTimeOffset? AddedDate { get; set; }
}

public sealed class ExamFormEntity
{
    public int ExamId { get; set; }
    public long StudentId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string NameOfExamApplyFor { get; set; } = string.Empty;
    public string MediumOfExam { get; set; } = string.Empty;
    public string ExamCentreFirstChoice { get; set; } = string.Empty;
    public string ExamCentreSecondChoice { get; set; } = string.Empty;
    public string ModulesToAppearInExam { get; set; } = string.Empty;
    public string FeeDetails { get; set; } = string.Empty;
    public DateTimeOffset? AddedDate { get; set; }
    public bool IsActive { get; set; }
}

public sealed class AdmitCardEntity
{
    public long Eid { get; set; }
    public long StudentId { get; set; }
    public DateTimeOffset? ExamDate { get; set; }
    public string? ExamTime { get; set; }
    public string? ExamCenter { get; set; }
    public string? CandidateName { get; set; }
    public int Pid { get; set; }
    public string? PaperName { get; set; }
    public bool IsExam { get; set; }
    public int? AdmitBatchWise { get; set; }
    public int? BatchId { get; set; }
    public DateTimeOffset? AddedDate { get; set; }
}

public sealed class ResultEntity
{
    public long ResultId { get; set; }
    public long StudentId { get; set; }
    public string RollNo { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string PeriodFromTo { get; set; } = string.Empty;
    public int? MaxTotal { get; set; } // m1
    public int? PublishFlag { get; set; } // m2 == 1
    public int? Total { get; set; }
    public decimal? Percentage { get; set; }
    public string? Divisions { get; set; }
    public DateTime? Dated { get; set; }
    public string? TotalObtainMarks { get; set; }
    public string? TotalMaximumMarks { get; set; }
    public string? TotalCourseName { get; set; }
    public string? CenterName { get; set; }
    public string? CityName { get; set; }
    public string? SerialNo { get; set; }
    public string? NoOfMonths { get; set; }
    public bool IsProjectShow { get; set; }
}

public sealed class OnlineResultSummary
{
    public long ResultId { get; set; }
    public string RollNo { get; set; } = string.Empty;
    public int PaperId { get; set; }
    public string PaperName { get; set; } = string.Empty;
    public int Marks { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? AddedDate { get; set; }
}

public sealed class CertificateRequestEntity
{
    public long Sid { get; set; }
    public string MobileNo { get; set; } = string.Empty;
    public string FatherMob { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public string AdmissionDate { get; set; } = string.Empty;
    public string CertificateStatus { get; set; } = string.Empty;
    public string CertificateFeeStatus { get; set; } = string.Empty;
    public string CertificateDeliveryStatus { get; set; } = string.Empty;
    public string CertificateDeliveryDate { get; set; } = string.Empty;
}
