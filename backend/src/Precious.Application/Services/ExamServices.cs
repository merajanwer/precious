using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Application.Services;

public interface IQuestionBankService
{
    Task<IReadOnlyList<QuestionPaperEntity>> GetQuestionsAsync(int? courseId, int? pid, CancellationToken cancellationToken = default);
    Task<int> CreateQuestionAsync(UpsertQuestionRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateQuestionAsync(long questId, UpsertQuestionRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteQuestionAsync(long questId, CancellationToken cancellationToken = default);
    Task<StartOnlineExamResponse?> StartOnlineExamAsync(int pid, CancellationToken cancellationToken = default);
    Task<OnlineExamSubmissionResult?> SubmitOnlineExamAsync(int pid, string candidateIdentifier, SubmitOnlineExamRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OnlineResultSummary>> GetOnlineResultsAsync(string? rollNo, string callerRole, string? callerUsername, CancellationToken cancellationToken = default);
}

public sealed class QuestionBankService : IQuestionBankService
{
    private readonly IQuestionBankRepository _repository;

    public QuestionBankService(IQuestionBankRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<QuestionPaperEntity>> GetQuestionsAsync(int? courseId, int? pid, CancellationToken cancellationToken = default)
        => _repository.GetQuestionsAsync(courseId, pid, cancellationToken);

    public Task<int> CreateQuestionAsync(UpsertQuestionRequest request, CancellationToken cancellationToken = default)
        => _repository.CreateQuestionAsync(request, cancellationToken);

    public Task<bool> UpdateQuestionAsync(long questId, UpsertQuestionRequest request, CancellationToken cancellationToken = default)
        => _repository.UpdateQuestionAsync(questId, request, cancellationToken);

    public Task<bool> DeleteQuestionAsync(long questId, CancellationToken cancellationToken = default)
        => _repository.DeleteQuestionAsync(questId, cancellationToken);

    public async Task<StartOnlineExamResponse?> StartOnlineExamAsync(int pid, CancellationToken cancellationToken = default)
    {
        var paper = await _repository.GetPaperAsync(pid, cancellationToken);
        if (paper is null)
            return null;

        var questions = await _repository.GetActiveQuestionsByPaperAsync(pid, cancellationToken);
        var randomized = questions
            .OrderBy(_ => Random.Shared.Next())
            .Select(q => new CandidateQuestionDto(q.QuestId, q.Question, q.Op1, q.Op2, q.Op3, q.Op4, q.PaperOption))
            .ToList();

        return new StartOnlineExamResponse(
            paper.Pid,
            paper.PaperName,
            paper.Time is > 0 ? paper.Time.Value : 30,
            randomized);
    }

    public async Task<OnlineExamSubmissionResult?> SubmitOnlineExamAsync(
        int pid,
        string candidateIdentifier,
        SubmitOnlineExamRequest request,
        CancellationToken cancellationToken = default)
    {
        var paper = await _repository.GetPaperAsync(pid, cancellationToken);
        if (paper is null)
            return null;

        var questions = await _repository.GetActiveQuestionsByPaperAsync(pid, cancellationToken);
        var answerKey = questions.ToDictionary(q => q.QuestId, q => q.RightAns.Trim());

        var answeredByQuest = request.Answers
            .GroupBy(a => a.QuestId)
            .ToDictionary(g => g.Key, g => g.Last().SelectedOption.Trim());

        var score = 0;
        foreach (var (questId, correctAnswer) in answerKey)
        {
            if (answeredByQuest.TryGetValue(questId, out var selected) &&
                string.Equals(selected, correctAnswer, StringComparison.OrdinalIgnoreCase))
            {
                score++;
            }
        }

        var total = questions.Count;
        var percentage = total > 0 ? Math.Round((decimal)score * 100m / total, 2) : 0m;
        var status = percentage >= 50m ? "Pass" : "Fail";

        await _repository.RecordOnlineAttemptAsync(candidateIdentifier, pid, score, status, cancellationToken);

        return new OnlineExamSubmissionResult(pid, paper.PaperName, candidateIdentifier, total, score, percentage, status);
    }

    public Task<IReadOnlyList<OnlineResultSummary>> GetOnlineResultsAsync(
        string? rollNo,
        string callerRole,
        string? callerUsername,
        CancellationToken cancellationToken = default)
    {
        var filter = callerRole is AppRoles.Student or AppRoles.ExamCandidate ? callerUsername : rollNo;
        return _repository.GetOnlineResultsAsync(filter, cancellationToken);
    }
}

public interface IExamOperationsService
{
    Task<IReadOnlyList<BatchScheduleEntity>> GetBatchesAsync(CancellationToken cancellationToken = default);
    Task<int> CreateBatchAsync(UpsertBatchScheduleRequest request, CancellationToken cancellationToken = default);
    Task<bool> ToggleBatchActiveAsync(int batchId, bool isActive, CancellationToken cancellationToken = default);
    Task<ExamFeeConfigEntity?> GetLatestFeeConfigAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExamFormEntity>> GetExamFormsAsync(long? studentId, string callerRole, long? callerStudentId, CancellationToken cancellationToken = default);
    Task<int> SubmitExamFormAsync(CreateExamFormRequest request, string callerRole, long? callerStudentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdmitCardEntity>> GetAdmitCardsAsync(long studentId, string callerRole, long? callerStudentId, CancellationToken cancellationToken = default);
    Task<bool> IssueAdmitCardsAsync(IssueAdmitCardRequest request, CancellationToken cancellationToken = default);
}

public sealed class ExamOperationsService : IExamOperationsService
{
    private readonly IExamOperationsRepository _examRepo;
    private readonly IStudentRepository _studentRepo;

    public ExamOperationsService(IExamOperationsRepository examRepo, IStudentRepository studentRepo)
    {
        _examRepo = examRepo;
        _studentRepo = studentRepo;
    }

    public Task<IReadOnlyList<BatchScheduleEntity>> GetBatchesAsync(CancellationToken cancellationToken = default)
        => _examRepo.GetBatchesAsync(cancellationToken);

    public Task<int> CreateBatchAsync(UpsertBatchScheduleRequest request, CancellationToken cancellationToken = default)
        => _examRepo.CreateBatchAsync(request, cancellationToken);

    public Task<bool> ToggleBatchActiveAsync(int batchId, bool isActive, CancellationToken cancellationToken = default)
        => _examRepo.ToggleBatchActiveAsync(batchId, isActive, cancellationToken);

    public Task<ExamFeeConfigEntity?> GetLatestFeeConfigAsync(CancellationToken cancellationToken = default)
        => _examRepo.GetLatestFeeConfigAsync(cancellationToken);

    public Task<IReadOnlyList<ExamFormEntity>> GetExamFormsAsync(
        long? studentId,
        string callerRole,
        long? callerStudentId,
        CancellationToken cancellationToken = default)
    {
        var effectiveId = callerRole is AppRoles.Student or AppRoles.ExamCandidate ? callerStudentId : studentId;
        return _examRepo.GetExamFormsAsync(effectiveId, cancellationToken);
    }

    public Task<int> SubmitExamFormAsync(
        CreateExamFormRequest request,
        string callerRole,
        long? callerStudentId,
        CancellationToken cancellationToken = default)
    {
        var effectiveStudentId = callerRole is AppRoles.Student or AppRoles.ExamCandidate
            ? callerStudentId ?? throw new InvalidOperationException("Student claim missing.")
            : request.StudentId ?? throw new ArgumentException("StudentId is required.");

        return _examRepo.CreateExamFormAsync(effectiveStudentId, request, cancellationToken);
    }

    public Task<IReadOnlyList<AdmitCardEntity>> GetAdmitCardsAsync(
        long studentId,
        string callerRole,
        long? callerStudentId,
        CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate && callerStudentId != studentId)
            return Task.FromResult<IReadOnlyList<AdmitCardEntity>>([]);

        return _examRepo.GetAdmitCardsByStudentAsync(studentId, cancellationToken);
    }

    public async Task<bool> IssueAdmitCardsAsync(IssueAdmitCardRequest request, CancellationToken cancellationToken = default)
    {
        var student = await _studentRepo.GetStudentByIdAsync(request.StudentId, cancellationToken);
        if (student is null || request.PaperIds.Count == 0)
            return false;

        await _examRepo.IssueAdmitCardsAsync(request, student.CandidateName, cancellationToken);
        return true;
    }
}

public interface IResultAndCertificateService
{
    Task<IReadOnlyList<ResultEntity>> GetResultsAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default);
    Task<(long ResultId, int TotalObtained, int TotalMaximum, decimal Percentage, string Grade)?> SaveResultAsync(CreateResultRequest request, CancellationToken cancellationToken = default);
    Task<bool> SetPublishStatusAsync(long resultId, bool isPublished, CancellationToken cancellationToken = default);
    Task<MarksheetPrintDto?> GetMarksheetAsync(long studentId, string callerRole, int? callerVillageId, long? callerStudentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CertificateRequestEntity>> GetCertificateRequestsAsync(CancellationToken cancellationToken = default);
    Task<long> CreateCertificateRequestAsync(CreateCertificateRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> UpdateCertificateStatusAsync(long sid, string certificateStatus, string feeStatus, string deliveryStatus, CancellationToken cancellationToken = default);
}

public sealed class ResultAndCertificateService : IResultAndCertificateService
{
    private readonly IResultAndCertificateRepository _resultRepo;
    private readonly IStudentRepository _studentRepo;

    public ResultAndCertificateService(IResultAndCertificateRepository resultRepo, IStudentRepository studentRepo)
    {
        _resultRepo = resultRepo;
        _studentRepo = studentRepo;
    }

    public Task<IReadOnlyList<ResultEntity>> GetResultsAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default)
        => _resultRepo.GetResultsAsync(callerRole == AppRoles.Franchisee ? callerVillageId ?? -1 : null, cancellationToken);

    public async Task<(long ResultId, int TotalObtained, int TotalMaximum, decimal Percentage, string Grade)?> SaveResultAsync(
        CreateResultRequest request,
        CancellationToken cancellationToken = default)
    {
        var student = await _studentRepo.GetStudentByIdAsync(request.StudentId, cancellationToken);
        if (student is null || request.PaperMarks.Count == 0)
            return null;

        var totalObtained = request.PaperMarks.Sum(p => p.ObtainedMarks);
        var totalMaximum = request.PaperMarks.Sum(p => p.MaximumMarks);
        if (totalMaximum <= 0)
            throw new ArgumentException("Total maximum marks must be greater than zero.");

        var percentage = Math.Round((decimal)totalObtained * 100m / totalMaximum, 2);
        var grade = ComputeLegacyGrade(percentage);

        var obtainCsv = string.Join(",", request.PaperMarks.Select(p => p.ObtainedMarks));
        var maxCsv = string.Join(",", request.PaperMarks.Select(p => p.MaximumMarks));
        var namesCsv = string.Join(",", request.PaperMarks.Select(p => p.PaperName.Trim()));

        var resultId = await _resultRepo.UpsertResultAsync(
            student.StudentId,
            student.RollNo,
            student.CourseEnrolled,
            totalObtained,
            totalMaximum,
            percentage,
            grade,
            request.PublishNow,
            obtainCsv,
            maxCsv,
            namesCsv,
            request.Dated ?? DateTime.UtcNow.Date,
            cancellationToken);

        return (resultId, totalObtained, totalMaximum, percentage, grade);
    }

    public Task<bool> SetPublishStatusAsync(long resultId, bool isPublished, CancellationToken cancellationToken = default)
        => _resultRepo.SetPublishStatusAsync(resultId, isPublished, cancellationToken);

    public async Task<MarksheetPrintDto?> GetMarksheetAsync(
        long studentId,
        string callerRole,
        int? callerVillageId,
        long? callerStudentId,
        CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate && callerStudentId != studentId)
            return null;

        var student = await _studentRepo.GetStudentByIdAsync(studentId, cancellationToken);
        if (student is null)
            return null;

        if (callerRole == AppRoles.Franchisee && student.Fvid != callerVillageId)
            return null;

        var res = await _resultRepo.GetResultByStudentIdAsync(studentId, cancellationToken);
        if (res is null)
            return null;

        var names = (res.TotalCourseName ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);
        var maxes = (res.TotalMaximumMarks ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);
        var obtains = (res.TotalObtainMarks ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);

        var rows = new List<MarksheetPaperRow>();
        for (var i = 0; i < names.Length; i++)
        {
            var max = i < maxes.Length && int.TryParse(maxes[i].Trim(), out var mv) ? mv : 100;
            var obt = i < obtains.Length && int.TryParse(obtains[i].Trim(), out var ov) ? ov : 0;
            rows.Add(new MarksheetPaperRow(names[i].Trim(), max, obt));
        }

        return new MarksheetPrintDto(
            res.ResultId,
            res.StudentId,
            res.RollNo,
            student.SerialNo,
            res.CandidateName,
            res.FatherName,
            res.CourseName,
            student.PeriodFromTo,
            student.NoOfMonths,
            student.CenterName ?? "Head Office",
            student.CityName ?? string.Empty,
            res.Dated,
            res.Total ?? 0,
            res.MaxTotal ?? 0,
            res.Percentage ?? 0m,
            res.Divisions ?? string.Empty,
            res.PublishFlag == 1,
            rows);
    }

    public Task<IReadOnlyList<CertificateRequestEntity>> GetCertificateRequestsAsync(CancellationToken cancellationToken = default)
        => _resultRepo.GetCertificateRequestsAsync(cancellationToken);

    public Task<long> CreateCertificateRequestAsync(CreateCertificateRequestDto request, CancellationToken cancellationToken = default)
        => _resultRepo.CreateCertificateRequestAsync(request, cancellationToken);

    public Task<bool> UpdateCertificateStatusAsync(long sid, string certificateStatus, string feeStatus, string deliveryStatus, CancellationToken cancellationToken = default)
        => _resultRepo.UpdateCertificateStatusAsync(sid, certificateStatus, feeStatus, deliveryStatus, cancellationToken);

    /// <summary>
    /// Exact grading scale preserved from Admin/CreateResult.cs lines 205-229.
    /// </summary>
    public static string ComputeLegacyGrade(decimal percentage) => percentage switch
    {
        >= 85m => "S",
        >= 75m => "A",
        >= 65m => "B",
        >= 55m => "C",
        >= 50m => "D",
        _ => "Fail"
    };
}
