using Dapper;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class AuthRepository : IAuthRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AuthRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<FranchAccount?> FindFranchByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(franchiseecode, '') AS FranchiseeCode,
                COALESCE(franchisename, '') AS FranchiseName,
                COALESCE(institutename, '') AS InstituteName,
                COALESCE(username, '') AS Username,
                password AS LegacyPassword,
                password_hash AS PasswordHash,
                COALESCE(role, 'Franchisee') AS Role,
                COALESCE(isactive, FALSE) AS IsActive,
                sid AS Sid,
                cid AS Cid,
                vid AS Vid
            FROM dbprecious.franch
            WHERE LOWER(username) = LOWER(@Username)
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<FranchAccount>(
            new CommandDefinition(sql, new { Username = username }, cancellationToken: cancellationToken));
    }

    public async Task<FranchAccount?> FindFranchByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(franchiseecode, '') AS FranchiseeCode,
                COALESCE(franchisename, '') AS FranchiseName,
                COALESCE(institutename, '') AS InstituteName,
                COALESCE(username, '') AS Username,
                password AS LegacyPassword,
                password_hash AS PasswordHash,
                COALESCE(role, 'Franchisee') AS Role,
                COALESCE(isactive, FALSE) AS IsActive,
                sid AS Sid,
                cid AS Cid,
                vid AS Vid
            FROM dbprecious.franch
            WHERE id = @Id
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<FranchAccount>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task UpdateFranchPasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.franch
            SET password_hash = @PasswordHash,
                password = NULL
            WHERE id = @Id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id, PasswordHash = passwordHash }, cancellationToken: cancellationToken));
    }

    public async Task<StudentAccount?> FindStudentForLoginAsync(string identifier, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                studentid AS StudentId,
                COALESCE(candidate_name, '') AS CandidateName,
                COALESCE(rollno, '') AS RollNo,
                COALESCE(date_of_birth, '') AS DateOfBirth,
                delevery AS LegacyDeliveryPassword,
                password_hash AS PasswordHash,
                COALESCE(isshow, FALSE) AS IsShow,
                COALESCE(isadmit, FALSE) AS IsAdmit,
                fvid AS Fvid,
                courseid AS CourseId,
                course_enrolled AS CourseEnrolled
            FROM dbprecious.student_form
            WHERE LOWER(rollno) = LOWER(@Identifier)
               OR LOWER(candidate_name) = LOWER(@Identifier)
            ORDER BY studentid DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StudentAccount>(
            new CommandDefinition(sql, new { Identifier = identifier }, cancellationToken: cancellationToken));
    }

    public async Task<StudentAccount?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                studentid AS StudentId,
                COALESCE(candidate_name, '') AS CandidateName,
                COALESCE(rollno, '') AS RollNo,
                COALESCE(date_of_birth, '') AS DateOfBirth,
                delevery AS LegacyDeliveryPassword,
                password_hash AS PasswordHash,
                COALESCE(isshow, FALSE) AS IsShow,
                COALESCE(isadmit, FALSE) AS IsAdmit,
                fvid AS Fvid,
                courseid AS CourseId,
                course_enrolled AS CourseEnrolled
            FROM dbprecious.student_form
            WHERE studentid = @StudentId
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StudentAccount>(
            new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken));
    }

    public async Task UpdateStudentPasswordHashAsync(long studentId, string passwordHash, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.student_form
            SET password_hash = @PasswordHash,
                delevery = NULL
            WHERE studentid = @StudentId;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await conn.ExecuteAsync(new CommandDefinition(sql, new { StudentId = studentId, PasswordHash = passwordHash }, cancellationToken: cancellationToken));
    }

    public async Task<CccPracticeCandidate?> FindCccCandidateByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(studentname, '') AS StudentName,
                COALESCE(email, '') AS Email,
                COALESCE(mobile, '') AS Mobile,
                password AS LegacyPassword,
                password_hash AS PasswordHash,
                COALESCE(isactive, FALSE) AS IsActive
            FROM dbprecious.studentcccpractice
            WHERE LOWER(email) = LOWER(@Email)
            ORDER BY id DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<CccPracticeCandidate>(
            new CommandDefinition(sql, new { Email = email }, cancellationToken: cancellationToken));
    }

    public async Task UpdateCccCandidatePasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.studentcccpractice
            SET password_hash = @PasswordHash,
                password = NULL
            WHERE id = @Id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id, PasswordHash = passwordHash }, cancellationToken: cancellationToken));
    }
}
