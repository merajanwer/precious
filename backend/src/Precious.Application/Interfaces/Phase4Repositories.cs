using Precious.Application.DTOs;
using Precious.Domain.Entities;

namespace Precious.Application.Interfaces;

public interface IQuestionBankRepository
{
    Task<IReadOnlyList<QuestionPaperEntity>> GetQuestionsAsync(int? courseId, int? pid, CancellationToken cancellationToken = default);
    Task<int> CreateQuestionAsync(UpsertQuestionRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateQuestionAsync(long questId, UpsertQuestionRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteQuestionAsync(long questId, CancellationToken cancellationToken = default);
    Task<PaperEntity?> GetPaperAsync(int pid, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QuestionPaperEntity>> GetActiveQuestionsByPaperAsync(int pid, CancellationToken cancellationToken = default);
    Task RecordOnlineAttemptAsync(string rollNo, int paperId, int marks, string status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OnlineResultSummary>> GetOnlineResultsAsync(string? rollNo, CancellationToken cancellationToken = default);
}

public interface IExamOperationsRepository
{
    Task<IReadOnlyList<BatchScheduleEntity>> GetBatchesAsync(CancellationToken cancellationToken = default);
    Task<int> CreateBatchAsync(UpsertBatchScheduleRequest request, CancellationToken cancellationToken = default);
    Task<bool> ToggleBatchActiveAsync(int batchId, bool isActive, CancellationToken cancellationToken = default);
    Task<ExamFeeConfigEntity?> GetLatestFeeConfigAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExamFormEntity>> GetExamFormsAsync(long? studentId, CancellationToken cancellationToken = default);
    Task<int> CreateExamFormAsync(long studentId, CreateExamFormRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdmitCardEntity>> GetAdmitCardsByStudentAsync(long studentId, CancellationToken cancellationToken = default);
    Task IssueAdmitCardsAsync(IssueAdmitCardRequest request, string candidateName, CancellationToken cancellationToken = default);
}

public interface IResultAndCertificateRepository
{
    Task<IReadOnlyList<ResultEntity>> GetResultsAsync(int? centerVillageId, CancellationToken cancellationToken = default);
    Task<ResultEntity?> GetResultByStudentIdAsync(long studentId, CancellationToken cancellationToken = default);
    Task<long> UpsertResultAsync(
        long studentId,
        string rollNo,
        string courseName,
        int totalObtained,
        int totalMaximum,
        decimal percentage,
        string grade,
        bool isPublished,
        string obtainMarksCsv,
        string maxMarksCsv,
        string paperNamesCsv,
        DateTime dated,
        CancellationToken cancellationToken = default);
    Task<bool> SetPublishStatusAsync(long resultId, bool isPublished, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CertificateRequestEntity>> GetCertificateRequestsAsync(CancellationToken cancellationToken = default);
    Task<long> CreateCertificateRequestAsync(CreateCertificateRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> UpdateCertificateStatusAsync(long sid, string certificateStatus, string feeStatus, string deliveryStatus, CancellationToken cancellationToken = default);
}
