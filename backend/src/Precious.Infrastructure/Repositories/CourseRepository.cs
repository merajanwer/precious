using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class CourseRepository : ICourseRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CourseRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                courseid AS CourseId,
                COALESCE(coursename, '') AS CourseName,
                COALESCE(coursefullname, '') AS CourseFullName,
                price AS Price,
                semester AS Semester,
                noofmonths AS NoOfMonths
            FROM dbprecious.course
            ORDER BY courseid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<CourseCatalogItem>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<CourseCatalogItem?> GetCourseByIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                courseid AS CourseId,
                COALESCE(coursename, '') AS CourseName,
                COALESCE(coursefullname, '') AS CourseFullName,
                price AS Price,
                semester AS Semester,
                noofmonths AS NoOfMonths
            FROM dbprecious.course
            WHERE courseid = @CourseId
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<CourseCatalogItem>(
            new CommandDefinition(sql, new { CourseId = courseId }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateCourseAsync(UpsertCourseRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.course (coursename, addeddate, coursefullname, price, semester, noofmonths)
            VALUES (@CourseName, NOW(), @CourseFullName, @Price, @Semester, @NoOfMonths)
            RETURNING courseid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateCourseAsync(int courseId, UpsertCourseRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.course
            SET coursename = @CourseName,
                coursefullname = @CourseFullName,
                price = @Price,
                semester = @Semester,
                noofmonths = @NoOfMonths
            WHERE courseid = @CourseId;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            CourseId = courseId,
            request.CourseName,
            request.CourseFullName,
            request.Price,
            request.Semester,
            request.NoOfMonths
        }, cancellationToken: cancellationToken));
        return rows > 0;
    }

    public async Task<bool> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.course WHERE courseid = @CourseId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { CourseId = courseId }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<PaperEntity>> GetPapersAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                pid AS Pid,
                COALESCE(papername, '') AS PaperName,
                addeddate AS AddedDate,
                time AS Time,
                noofquestion AS NoOfQuestion,
                orders AS Orders,
                orders1 AS Orders1,
                examdate AS ExamDate,
                examtime AS ExamTime
            FROM dbprecious.paper
            ORDER BY COALESCE(orders, 9999) ASC, pid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<PaperEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreatePaperAsync(UpsertPaperRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.paper (papername, addeddate, time, noofquestion, orders, examdate, examtime)
            VALUES (@PaperName, NOW(), COALESCE(@Time, 0), @NoOfQuestion, @Orders, @ExamDate, @ExamTime)
            RETURNING pid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdatePaperAsync(int pid, UpsertPaperRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.paper
            SET papername = @PaperName,
                time = COALESCE(@Time, 0),
                noofquestion = @NoOfQuestion,
                orders = @Orders,
                examdate = @ExamDate,
                examtime = @ExamTime
            WHERE pid = @Pid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            Pid = pid,
            request.PaperName,
            request.Time,
            request.NoOfQuestion,
            request.Orders,
            request.ExamDate,
            request.ExamTime
        }, cancellationToken: cancellationToken));
        return rows > 0;
    }

    public async Task<bool> DeletePaperAsync(int pid, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.paper WHERE pid = @Pid;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Pid = pid }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<CoursePaperMappingEntity>> GetCoursePapersAsync(int courseId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                m.mid AS Mid,
                m.courseid AS CourseId,
                COALESCE(c.coursename, '') AS CourseName,
                m.pid AS Pid,
                COALESCE(p.papername, '') AS PaperName,
                p.time AS Time,
                p.orders AS Orders,
                p.examdate AS ExamDate,
                p.examtime AS ExamTime
            FROM dbprecious.mapcourse m
            INNER JOIN dbprecious.course c ON c.courseid = m.courseid
            INNER JOIN dbprecious.paper p ON p.pid = m.pid
            WHERE m.courseid = @CourseId
            ORDER BY COALESCE(p.orders, 9999) ASC, p.pid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<CoursePaperMappingEntity>(
            new CommandDefinition(sql, new { CourseId = courseId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task ReplaceCoursePapersAsync(int courseId, IReadOnlyList<int> paperIds, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        await conn.ExecuteAsync(
            new CommandDefinition("DELETE FROM dbprecious.mapcourse WHERE courseid = @CourseId;", new { CourseId = courseId }, tx, cancellationToken: cancellationToken));

        foreach (var pid in paperIds)
        {
            await conn.ExecuteAsync(
                new CommandDefinition("INSERT INTO dbprecious.mapcourse (courseid, pid) VALUES (@CourseId, @Pid);", new { CourseId = courseId, Pid = pid }, tx, cancellationToken: cancellationToken));
        }

        tx.Commit();
    }
}
