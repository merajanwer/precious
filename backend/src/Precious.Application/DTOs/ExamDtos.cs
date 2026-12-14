using System.ComponentModel.DataAnnotations;

namespace Precious.Application.DTOs;

public sealed class UpsertQuestionRequest
{
    [Required]
    [MaxLength(4000)]
    public string Question { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Op1 { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Op2 { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Op3 { get; set; }

    [MaxLength(2000)]
    public string? Op4 { get; set; }

    [Required]
    [MaxLength(200)]
    public string RightAns { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }

    [Range(1, int.MaxValue)]
    public int Pid { get; set; }

    [Required]
    public string PaperOption { get; set; } = "4";
}

public sealed record CandidateQuestionDto(
    long QuestId,
    string Question,
    string Op1,
    string Op2,
    string? Op3,
    string? Op4,
    string PaperOption);

public sealed record StartOnlineExamResponse(
    int PaperId,
    string PaperName,
    int DurationMinutes,
    IReadOnlyList<CandidateQuestionDto> Questions);

public sealed class SubmitOnlineExamRequest
{
    public List<ExamAnswerItem> Answers { get; set; } = [];
}

public sealed record ExamAnswerItem(long QuestId, string SelectedOption);

public sealed record OnlineExamSubmissionResult(
    int PaperId,
    string PaperName,
    string CandidateIdentifier,
    int TotalQuestions,
    int Score,
    decimal Percentage,
    string Status);

public sealed class UpsertBatchScheduleRequest
{
    [Required]
    [MaxLength(200)]
    public string Batch { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string ExamCentreCode { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string ExamCenterAddress { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ReportingTime { get; set; } = "09:30 AM";

    [MaxLength(200)]
    public string ExamDuration { get; set; } = "2 Hours";

    public DateTimeOffset? ExamStartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class CreateExamFormRequest
{
    public long? StudentId { get; set; }

    [Required]
    [MaxLength(2000)]
    public string NameOfExamApplyFor { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string MediumOfExam { get; set; } = "English";

    [Required]
    [MaxLength(2000)]
    public string ExamCentreFirstChoice { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string ExamCentreSecondChoice { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string ModulesToAppearInExam { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string FeeDetails { get; set; } = string.Empty;
}

public sealed class IssueAdmitCardRequest
{
    [Range(1, long.MaxValue)]
    public long StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int BatchId { get; set; }

    [Required]
    [MaxLength(50)]
    public string ExamCenter { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ExamTime { get; set; } = "10:00 AM";

    [Required]
    public List<int> PaperIds { get; set; } = [];
}

public sealed record CreateResultRequest
{
    [Range(1, long.MaxValue)]
    public long StudentId { get; set; }

    public DateTime? Dated { get; set; }
    public bool PublishNow { get; set; } = true;

    [Required]
    public List<PaperMarkInput> PaperMarks { get; set; } = [];
}

public sealed record PaperMarkInput(string PaperName, int ObtainedMarks, int MaximumMarks);

public sealed record MarksheetPaperRow(string PaperName, int MaximumMarks, int ObtainedMarks);

public sealed record MarksheetPrintDto(
    long ResultId,
    long StudentId,
    string RollNo,
    string SerialNo,
    string CandidateName,
    string FatherName,
    string CourseName,
    string PeriodFromTo,
    string NoOfMonths,
    string CenterName,
    string CityName,
    DateTime? Dated,
    int TotalObtained,
    int TotalMaximum,
    decimal Percentage,
    string Grade,
    bool IsPublished,
    IReadOnlyList<MarksheetPaperRow> Papers);

public sealed class CreateCertificateRequestDto
{
    [Required]
    [MaxLength(50)]
    public string CandidateName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string FatherName { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string MobileNo { get; set; } = string.Empty;

    [MaxLength(15)]
    public string FatherMob { get; set; } = string.Empty;

    [MaxLength(15)]
    public string DateOfBirth { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Course { get; set; } = string.Empty;

    [MaxLength(15)]
    public string AdmissionDate { get; set; } = string.Empty;
}
