using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class ExamOperationsRepository : IExamOperationsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ExamOperationsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<BatchScheduleEntity>> GetBatchesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                batchid AS BatchId,
                semesterexam AS SemesterExam,
                COALESCE(examcentrecode, '') AS ExamCentreCode,
                examstartdate AS ExamStartDate,
                COALESCE(examcenteraddress, '') AS ExamCenterAddress,
                COALESCE(batch, '') AS Batch,
                COALESCE(reportingtime, '') AS ReportingTime,
                COALESCE(examduratiom, '') AS ExamDuration,
                COALESCE(isactive, FALSE) AS IsActive,
                franchid AS FranchId,
                enddate AS EndDate
            FROM dbprecious.batchschedule
            ORDER BY batchid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<BatchScheduleEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateBatchAsync(UpsertBatchScheduleRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.batchschedule (
                batch, examcentrecode, examcenteraddress, reportingtime, examduratiom,
                examstartdate, enddate, isactive
            )
            VALUES (
                @Batch, @ExamCentreCode, @ExamCenterAddress, @ReportingTime, @ExamDuration,
                @ExamStartDate, @EndDate, @IsActive
            )
            RETURNING batchid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> ToggleBatchActiveAsync(int batchId, bool isActive, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbprecious.batchschedule SET isactive = @IsActive WHERE batchid = @BatchId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { BatchId = batchId, IsActive = isActive }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<ExamFeeConfigEntity?> GetLatestFeeConfigAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(modulewisefee, 0) AS ModuleWiseFee,
                COALESCE(practicalmodulefee, 0) AS PracticalModuleFee,
                COALESCE(examformprocessingfees, 0) AS ExamFormProcessingFees,
                COALESCE(latefeesfine, 0) AS LateFeesFine,
                addeddate AS AddedDate
            FROM dbprecious.examfeemodulewise
            WHERE COALESCE(isdeleted, FALSE) = FALSE
            ORDER BY id DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<ExamFeeConfigEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ExamFormEntity>> GetExamFormsAsync(long? studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                e.examid AS ExamId,
                COALESCE(e.studentid, 0) AS StudentId,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(s.course_enrolled, '') AS CourseName,
                COALESCE(e.nameofexamapplyfor, '') AS NameOfExamApplyFor,
                COALESCE(e.mediumofexam, '') AS MediumOfExam,
                COALESCE(e.examcentrefirstchoice, '') AS ExamCentreFirstChoice,
                COALESCE(e.examcentresecondchoice, '') AS ExamCentreSecondChoice,
                COALESCE(e.modulestoappearinexam, '') AS ModulesToAppearInExam,
                COALESCE(e.feedetails, '') AS FeeDetails,
                e.addeddate AS AddedDate,
                COALESCE(e.isactive, TRUE) AS IsActive
            FROM dbprecious.examform e
            LEFT JOIN dbprecious.student_form s ON s.studentid = e.studentid
            WHERE (@StudentId IS NULL OR e.studentid = @StudentId)
            ORDER BY e.examid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<ExamFormEntity>(new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateExamFormAsync(long studentId, CreateExamFormRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.examform (
                studentid, nameofexamapplyfor, mediumofexam, examcentrefirstchoice,
                examcentresecondchoice, modulestoappearinexam, feedetails, addeddate, isactive
            )
            VALUES (
                @StudentId, @NameOfExamApplyFor, @MediumOfExam, @ExamCentreFirstChoice,
                @ExamCentreSecondChoice, @ModulesToAppearInExam, @FeeDetails, NOW(), TRUE
            )
            RETURNING examid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            StudentId = studentId,
            request.NameOfExamApplyFor,
            request.MediumOfExam,
            request.ExamCentreFirstChoice,
            request.ExamCentreSecondChoice,
            request.ModulesToAppearInExam,
            request.FeeDetails
        }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<AdmitCardEntity>> GetAdmitCardsByStudentAsync(long studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                a.eid AS Eid,
                COALESCE(a.stuid, 0) AS StudentId,
                a.examdate AS ExamDate,
                a.examtime AS ExamTime,
                a.examcenter AS ExamCenter,
                a.candidatename AS CandidateName,
                COALESCE(a.pid, 0) AS Pid,
                p.papername AS PaperName,
                COALESCE(a.isexam, FALSE) AS IsExam,
                a.admitbatchwise AS AdmitBatchWise,
                a.batchid AS BatchId,
                a.addeddate AS AddedDate
            FROM dbprecious.admitcard a
            LEFT JOIN dbprecious.paper p ON p.pid = a.pid
            WHERE a.stuid = @StudentId
            ORDER BY a.eid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<AdmitCardEntity>(new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task IssueAdmitCardsAsync(IssueAdmitCardRequest request, string candidateName, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        var nextBatchNo = await conn.ExecuteScalarAsync<int>(
            new CommandDefinition("SELECT COALESCE(MAX(admitbatchwise), 0) + 1 FROM dbprecious.admitcard WHERE stuid = @StudentId;",
                new { request.StudentId }, tx, cancellationToken: cancellationToken));

        foreach (var pid in request.PaperIds.Distinct())
        {
            await conn.ExecuteAsync(new CommandDefinition("""
                INSERT INTO dbprecious.admitcard (
                    stuid, examdate, examtime, examcenter, candidatename, pid, isexam, admitbatchwise, batchid, addeddate
                )
                VALUES (
                    @StudentId, NOW(), @ExamTime, @ExamCenter, @CandidateName, @Pid, FALSE, @BatchNo, @BatchId, NOW()
                );
                """, new
            {
                request.StudentId,
                request.ExamTime,
                request.ExamCenter,
                CandidateName = candidateName,
                Pid = pid,
                BatchNo = nextBatchNo,
                request.BatchId
            }, tx, cancellationToken: cancellationToken));
        }

        await conn.ExecuteAsync(new CommandDefinition(
            "UPDATE dbprecious.student_form SET isadmit = TRUE WHERE studentid = @StudentId;",
            new { request.StudentId }, tx, cancellationToken: cancellationToken));

        tx.Commit();
    }
}
