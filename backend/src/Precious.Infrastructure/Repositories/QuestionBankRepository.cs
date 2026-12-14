using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class QuestionBankRepository : IQuestionBankRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public QuestionBankRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<QuestionPaperEntity>> GetQuestionsAsync(int? courseId, int? pid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                q.questid AS QuestId,
                COALESCE(q.question, '') AS Question,
                COALESCE(q.op1, '') AS Op1,
                COALESCE(q.op2, '') AS Op2,
                q.op3 AS Op3,
                q.op4 AS Op4,
                COALESCE(q.rightans, '') AS RightAns,
                COALESCE(q.is_deleted, FALSE) AS IsDeleted,
                q.added_date AS AddedDate,
                q.courseid AS CourseId,
                c.coursename AS CourseName,
                q.pid AS Pid,
                p.papername AS PaperName,
                COALESCE(q.paperoption, '4') AS PaperOption
            FROM dbprecious.questionpaper q
            LEFT JOIN dbprecious.course c ON c.courseid = q.courseid
            LEFT JOIN dbprecious.paper p ON p.pid = q.pid
            WHERE COALESCE(q.is_deleted, FALSE) = FALSE
              AND (@CourseId IS NULL OR q.courseid = @CourseId)
              AND (@Pid IS NULL OR q.pid = @Pid)
            ORDER BY q.questid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<QuestionPaperEntity>(
            new CommandDefinition(sql, new { CourseId = courseId, Pid = pid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateQuestionAsync(UpsertQuestionRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.questionpaper (
                question, op1, op2, op3, op4, rightans, is_deleted, added_date, courseid, pid, paperoption
            )
            VALUES (
                @Question, @Op1, @Op2, @Op3, @Op4, @RightAns, FALSE, NOW(), @CourseId, @Pid, @PaperOption
            )
            RETURNING questid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateQuestionAsync(long questId, UpsertQuestionRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.questionpaper
            SET question = @Question,
                op1 = @Op1,
                op2 = @Op2,
                op3 = @Op3,
                op4 = @Op4,
                rightans = @RightAns,
                courseid = @CourseId,
                pid = @Pid,
                paperoption = @PaperOption
            WHERE questid = @QuestId;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var affected = await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            QuestId = questId,
            request.Question,
            request.Op1,
            request.Op2,
            request.Op3,
            request.Op4,
            request.RightAns,
            request.CourseId,
            request.Pid,
            request.PaperOption
        }, cancellationToken: cancellationToken));
        return affected > 0;
    }

    public async Task<bool> DeleteQuestionAsync(long questId, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbprecious.questionpaper SET is_deleted = TRUE WHERE questid = @QuestId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { QuestId = questId }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<PaperEntity?> GetPaperAsync(int pid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT pid AS Pid, COALESCE(papername, '') AS PaperName, time AS Time, noofquestion AS NoOfQuestion
            FROM dbprecious.paper
            WHERE pid = @Pid
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<PaperEntity>(new CommandDefinition(sql, new { Pid = pid }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<QuestionPaperEntity>> GetActiveQuestionsByPaperAsync(int pid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                questid AS QuestId,
                COALESCE(question, '') AS Question,
                COALESCE(op1, '') AS Op1,
                COALESCE(op2, '') AS Op2,
                op3 AS Op3,
                op4 AS Op4,
                COALESCE(rightans, '') AS RightAns,
                COALESCE(paperoption, '4') AS PaperOption
            FROM dbprecious.questionpaper
            WHERE pid = @Pid
              AND COALESCE(is_deleted, FALSE) = FALSE
            ORDER BY questid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<QuestionPaperEntity>(new CommandDefinition(sql, new { Pid = pid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task RecordOnlineAttemptAsync(string rollNo, int paperId, int marks, string status, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        await conn.ExecuteAsync(new CommandDefinition("""
            INSERT INTO dbprecious.attendexam (rollno, paperid, addeddate, mark)
            VALUES (@RollNo, @PaperId, NOW(), @Marks);
            """, new { RollNo = rollNo, PaperId = paperId, Marks = marks }, tx, cancellationToken: cancellationToken));

        await conn.ExecuteAsync(new CommandDefinition("""
            INSERT INTO dbprecious.onlineresult (rollno, marks, status, is_deleted, added_date, paperid)
            VALUES (@RollNo, @Marks, @Status, 0, NOW(), @PaperId);
            """, new { RollNo = rollNo, Marks = marks, Status = status, PaperId = paperId }, tx, cancellationToken: cancellationToken));

        tx.Commit();
    }

    public async Task<IReadOnlyList<OnlineResultSummary>> GetOnlineResultsAsync(string? rollNo, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                r.resultid AS ResultId,
                COALESCE(r.rollno, '') AS RollNo,
                COALESCE(r.paperid, 0) AS PaperId,
                COALESCE(p.papername, '') AS PaperName,
                COALESCE(r.marks, 0) AS Marks,
                COALESCE(r.status, '') AS Status,
                r.added_date AS AddedDate
            FROM dbprecious.onlineresult r
            LEFT JOIN dbprecious.paper p ON p.pid = r.paperid
            WHERE COALESCE(r.is_deleted, 0) = 0
              AND (@RollNo IS NULL OR LOWER(r.rollno) = LOWER(@RollNo))
            ORDER BY r.resultid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<OnlineResultSummary>(
            new CommandDefinition(sql, new { RollNo = string.IsNullOrWhiteSpace(rollNo) ? null : rollNo }, cancellationToken: cancellationToken));
        return rows.ToList();
    }
}
