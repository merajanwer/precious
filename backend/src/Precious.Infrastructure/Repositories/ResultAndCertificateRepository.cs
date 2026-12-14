using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class ResultAndCertificateRepository : IResultAndCertificateRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ResultAndCertificateRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ResultEntity>> GetResultsAsync(int? centerVillageId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                r.resultid AS ResultId,
                COALESCE(r.studentid, 0) AS StudentId,
                COALESCE(r.rollno, s.rollno, '') AS RollNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(r.coursename, s.course_enrolled, '') AS CourseName,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                r.m1 AS MaxTotal,
                r.m2 AS PublishFlag,
                r.total AS Total,
                r.percentage AS Percentage,
                r.divisions AS Divisions,
                r.dated AS Dated,
                r.totalobtainmarks AS TotalObtainMarks,
                r.totalmaximummarks AS TotalMaximumMarks,
                r.totalcoursename AS TotalCourseName,
                v.villagename AS CenterName,
                ct.cityname AS CityName,
                s.serialno AS SerialNo,
                s.noofmonths AS NoOfMonths,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow
            FROM dbprecious.result r
            INNER JOIN dbprecious.student_form s ON s.studentid = r.studentid
            LEFT JOIN dbprecious.village v ON v.vid = s.fvid
            LEFT JOIN dbprecious.city ct ON ct.cid = s.fcid
            WHERE (@CenterVillageId IS NULL OR s.fvid = @CenterVillageId)
            ORDER BY r.resultid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<ResultEntity>(
            new CommandDefinition(sql, new { CenterVillageId = centerVillageId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<ResultEntity?> GetResultByStudentIdAsync(long studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                r.resultid AS ResultId,
                COALESCE(r.studentid, 0) AS StudentId,
                COALESCE(r.rollno, s.rollno, '') AS RollNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(r.coursename, s.course_enrolled, '') AS CourseName,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                r.m1 AS MaxTotal,
                r.m2 AS PublishFlag,
                r.total AS Total,
                r.percentage AS Percentage,
                r.divisions AS Divisions,
                r.dated AS Dated,
                r.totalobtainmarks AS TotalObtainMarks,
                r.totalmaximummarks AS TotalMaximumMarks,
                r.totalcoursename AS TotalCourseName,
                v.villagename AS CenterName,
                ct.cityname AS CityName,
                s.serialno AS SerialNo,
                s.noofmonths AS NoOfMonths,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow
            FROM dbprecious.result r
            INNER JOIN dbprecious.student_form s ON s.studentid = r.studentid
            LEFT JOIN dbprecious.village v ON v.vid = s.fvid
            LEFT JOIN dbprecious.city ct ON ct.cid = s.fcid
            WHERE r.studentid = @StudentId
            ORDER BY r.resultid DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<ResultEntity>(
            new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken));
    }

    public async Task<long> UpsertResultAsync(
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
        CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        await conn.ExecuteAsync(
            new CommandDefinition("DELETE FROM dbprecious.result WHERE studentid = @StudentId;",
                new { StudentId = studentId }, tx, cancellationToken: cancellationToken));

        var resultId = await conn.ExecuteScalarAsync<long>(new CommandDefinition("""
            INSERT INTO dbprecious.result (
                studentid, rollno, coursename, m1, m2, dated, total, percentage, divisions,
                totalobtainmarks, totalmaximummarks, totalcoursename
            )
            VALUES (
                @StudentId, @RollNo, @CourseName, @MaxTotal, @PublishFlag, @Dated, @Total, @Percentage, @Grade,
                @ObtainCsv, @MaxCsv, @NamesCsv
            )
            RETURNING resultid;
            """, new
        {
            StudentId = studentId,
            RollNo = rollNo,
            CourseName = courseName,
            MaxTotal = totalMaximum,
            PublishFlag = isPublished ? 1 : 0,
            Dated = dated.Date,
            Total = totalObtained,
            Percentage = percentage,
            Grade = grade,
            ObtainCsv = obtainMarksCsv,
            MaxCsv = maxMarksCsv,
            NamesCsv = paperNamesCsv
        }, tx, cancellationToken: cancellationToken));

        tx.Commit();
        return resultId;
    }

    public async Task<bool> SetPublishStatusAsync(long resultId, bool isPublished, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbprecious.result SET m2 = @PublishFlag WHERE resultid = @ResultId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { ResultId = resultId, PublishFlag = isPublished ? 1 : 0 }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<CertificateRequestEntity>> GetCertificateRequestsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                sid AS Sid,
                COALESCE(mobile_no_home_or_student, '') AS MobileNo,
                COALESCE(father_mob, '') AS FatherMob,
                COALESCE(condidate_name, '') AS CandidateName,
                COALESCE(father_name, '') AS FatherName,
                COALESCE(date_of_birth, '') AS DateOfBirth,
                COALESCE(course, '') AS Course,
                COALESCE(admission_date, '') AS AdmissionDate,
                COALESCE(certificate_status, 'Pending') AS CertificateStatus,
                COALESCE(certificate_fee_status, 'Pending') AS CertificateFeeStatus,
                COALESCE(certificate_delivery_status, 'Pending') AS CertificateDeliveryStatus,
                COALESCE(certificate_delivery_date, '') AS CertificateDeliveryDate
            FROM dbprecious.certificaterequestform
            ORDER BY sid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<CertificateRequestEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateCertificateRequestAsync(CreateCertificateRequestDto request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.certificaterequestform (
                mobile_no_home_or_student, father_mob, condidate_name, father_name,
                date_of_birth, course, admission_date, certificate_status,
                certificate_fee_status, certificate_delivery_status, certificate_delivery_date
            )
            VALUES (
                @MobileNo, @FatherMob, @CandidateName, @FatherName,
                @DateOfBirth, @Course, @AdmissionDate, 'Requested', 'Pending', 'Not Dispatched', ''
            )
            RETURNING sid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateCertificateStatusAsync(long sid, string certificateStatus, string feeStatus, string deliveryStatus, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.certificaterequestform
            SET certificate_status = @CertificateStatus,
                certificate_fee_status = @FeeStatus,
                certificate_delivery_status = @DeliveryStatus,
                certificate_delivery_date = CASE WHEN @DeliveryStatus = 'Delivered' THEN TO_CHAR(NOW(), 'YYYY-MM-DD') ELSE certificate_delivery_date END
            WHERE sid = @Sid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            Sid = sid,
            CertificateStatus = certificateStatus,
            FeeStatus = feeStatus,
            DeliveryStatus = deliveryStatus
        }, cancellationToken: cancellationToken)) > 0;
    }
}
