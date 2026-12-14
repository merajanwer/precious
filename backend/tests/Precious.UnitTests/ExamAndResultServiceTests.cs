using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;
using Xunit;

namespace Precious.UnitTests;

public sealed class ExamAndResultServiceTests
{
    [Theory]
    [InlineData(92, "S")]
    [InlineData(85, "S")]
    [InlineData(78, "A")]
    [InlineData(66, "B")]
    [InlineData(58, "C")]
    [InlineData(50, "D")]
    [InlineData(49.5, "Fail")]
    public void ComputeLegacyGrade_MatchesLegacyCreateResultThresholds(decimal pct, string expectedGrade)
    {
        Assert.Equal(expectedGrade, ResultAndCertificateService.ComputeLegacyGrade(pct));
    }

    [Fact]
    public async Task OnlineExam_StartOmitsAnswers_AndSubmitGradesServerSide()
    {
        var repo = new InMemoryQuestionBankRepository();
        var sut = new QuestionBankService(repo);

        var start = await sut.StartOnlineExamAsync(1);
        Assert.NotNull(start);
        Assert.Equal(2, start!.Questions.Count);
        Assert.DoesNotContain(start.Questions, q => string.IsNullOrEmpty(q.Question));

        var result = await sut.SubmitOnlineExamAsync(1, "PC/UP/001", new SubmitOnlineExamRequest
        {
            Answers =
            [
                new ExamAnswerItem(10, "Ctrl + S"),
                new ExamAnswerItem(11, "Wrong Option")
            ]
        });

        Assert.NotNull(result);
        Assert.Equal(1, result!.Score);
        Assert.Equal(50.00m, result.Percentage);
        Assert.Equal("Pass", result.Status);
        Assert.Single(repo.RecordedAttempts);
    }

    [Fact]
    public async Task SaveResult_ComputesTotalsPercentageAndGrade_AndBuildsMarksheet()
    {
        var resultRepo = new InMemoryResultRepository();
        var studentRepo = new StubStudentRepo();
        var sut = new ResultAndCertificateService(resultRepo, studentRepo);

        var saved = await sut.SaveResultAsync(new CreateResultRequest
        {
            StudentId = 1,
            PublishNow = true,
            PaperMarks =
            [
                new PaperMarkInput("Fundamentals", 85, 100),
                new PaperMarkInput("Tally", 85, 100)
            ]
        });

        Assert.NotNull(saved);
        Assert.Equal(170, saved!.Value.TotalObtained);
        Assert.Equal(200, saved.Value.TotalMaximum);
        Assert.Equal(85.00m, saved.Value.Percentage);
        Assert.Equal("S", saved.Value.Grade);

        var marksheet = await sut.GetMarksheetAsync(1, AppRoles.Student, null, callerStudentId: 1);
        Assert.NotNull(marksheet);
        Assert.Equal(2, marksheet!.Papers.Count);
        Assert.Null(await sut.GetMarksheetAsync(1, AppRoles.Student, null, callerStudentId: 999));
    }

    private sealed class InMemoryQuestionBankRepository : IQuestionBankRepository
    {
        public List<(string RollNo, int PaperId, int Marks, string Status)> RecordedAttempts { get; } = [];
        private readonly List<QuestionPaperEntity> _questions =
        [
            new() { QuestId = 10, Question = "Q1", Op1 = "Ctrl + S", Op2 = "Ctrl + P", RightAns = "Ctrl + S", PaperOption = "2" },
            new() { QuestId = 11, Question = "Q2", Op1 = "CPU", Op2 = "Wrong Option", RightAns = "CPU", PaperOption = "2" }
        ];

        public Task<IReadOnlyList<QuestionPaperEntity>> GetQuestionsAsync(int? courseId, int? pid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<QuestionPaperEntity>>(_questions);
        public Task<int> CreateQuestionAsync(UpsertQuestionRequest request, CancellationToken cancellationToken = default) => Task.FromResult(12);
        public Task<bool> UpdateQuestionAsync(long questId, UpsertQuestionRequest request, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> DeleteQuestionAsync(long questId, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<PaperEntity?> GetPaperAsync(int pid, CancellationToken cancellationToken = default)
            => Task.FromResult<PaperEntity?>(pid == 1 ? new PaperEntity { Pid = 1, PaperName = "Fundamentals", Time = 30 } : null);
        public Task<IReadOnlyList<QuestionPaperEntity>> GetActiveQuestionsByPaperAsync(int pid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<QuestionPaperEntity>>(_questions);
        public Task RecordOnlineAttemptAsync(string rollNo, int paperId, int marks, string status, CancellationToken cancellationToken = default)
        {
            RecordedAttempts.Add((rollNo, paperId, marks, status));
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<OnlineResultSummary>> GetOnlineResultsAsync(string? rollNo, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<OnlineResultSummary>>([]);
    }

    private sealed class StubStudentRepo : IStudentRepository
    {
        private readonly StudentDetailRecord _student = new()
        {
            StudentId = 1,
            RollNo = "PC/UP/001",
            CandidateName = "Aarav",
            FatherName = "Rajesh",
            CourseEnrolled = "ADCA",
            SerialNo = "CLP-91/12261",
            PeriodFromTo = "JAN-2026-DEC-2026",
            Fvid = 1
        };

        public Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(StudentFilterQuery query, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<StudentSummaryRecord>>([]);
        public Task<StudentDetailRecord?> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult<StudentDetailRecord?>(studentId == 1 ? _student : null);
        public Task<long> GetNextStudentSequenceAsync(CancellationToken cancellationToken = default) => Task.FromResult(2L);
        public Task<long> CreateStudentAsync(UpsertStudentRequest request, string courseName, string formNo, string rollNo, string serialNo, string passwordHash, bool isShow, CancellationToken cancellationToken = default)
            => Task.FromResult(2L);
        public Task<bool> UpdateStudentAsync(long studentId, UpsertStudentRequest request, string courseName, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> DeleteStudentAsync(long studentId, CancellationToken cancellationToken = default) => Task.FromResult(true);
    }

    private sealed class InMemoryResultRepository : IResultAndCertificateRepository
    {
        private ResultEntity? _stored;
        public Task<IReadOnlyList<ResultEntity>> GetResultsAsync(int? centerVillageId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ResultEntity>>(_stored is null ? [] : [_stored]);
        public Task<ResultEntity?> GetResultByStudentIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult(_stored?.StudentId == studentId ? _stored : null);
        public Task<long> UpsertResultAsync(long studentId, string rollNo, string courseName, int totalObtained, int totalMaximum, decimal percentage, string grade, bool isPublished, string obtainMarksCsv, string maxMarksCsv, string paperNamesCsv, DateTime dated, CancellationToken cancellationToken = default)
        {
            _stored = new ResultEntity
            {
                ResultId = 77,
                StudentId = studentId,
                RollNo = rollNo,
                CourseName = courseName,
                Total = totalObtained,
                MaxTotal = totalMaximum,
                Percentage = percentage,
                Divisions = grade,
                PublishFlag = isPublished ? 1 : 0,
                TotalObtainMarks = obtainMarksCsv,
                TotalMaximumMarks = maxMarksCsv,
                TotalCourseName = paperNamesCsv,
                Dated = dated
            };
            return Task.FromResult(77L);
        }
        public Task<bool> SetPublishStatusAsync(long resultId, bool isPublished, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<IReadOnlyList<CertificateRequestEntity>> GetCertificateRequestsAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CertificateRequestEntity>>([]);
        public Task<long> CreateCertificateRequestAsync(CreateCertificateRequestDto request, CancellationToken cancellationToken = default) => Task.FromResult(1L);
        public Task<bool> UpdateCertificateStatusAsync(long sid, string certificateStatus, string feeStatus, string deliveryStatus, CancellationToken cancellationToken = default) => Task.FromResult(true);
    }
}
