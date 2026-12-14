using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class PublicPortalRepository : IPublicPortalRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PublicPortalRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(string? search, CancellationToken cancellationToken = default)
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
            WHERE (@Search IS NULL OR coursename ILIKE '%' || @Search || '%' OR coursefullname ILIKE '%' || @Search || '%')
            ORDER BY coursename ASC, courseid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<CourseCatalogItem>(
            new CommandDefinition(sql, new { Search = string.IsNullOrWhiteSpace(search) ? null : search }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<StudentVerificationRecord?> FindStudentByRollNoAsync(string rollNo, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.studentid AS StudentId,
                COALESCE(s.form_no, '') AS FormNo,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(s.date_of_birth, '') AS DateOfBirth,
                COALESCE(c.coursename, s.course_enrolled, '') AS CourseName,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                s.path AS PhotoPath,
                COALESCE(s.isshow, FALSE) AS IsShow,
                COALESCE(s.isadmit, FALSE) AS IsAdmit,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow
            FROM dbprecious.student_form s
            LEFT JOIN dbprecious.course c ON c.courseid = s.courseid
            WHERE LOWER(s.rollno) = LOWER(@RollNo)
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StudentVerificationRecord>(
            new CommandDefinition(sql, new { RollNo = rollNo }, cancellationToken: cancellationToken));
    }

    public async Task<StudentVerificationRecord?> FindStudentByNameAndDobAsync(string candidateName, string dateOfBirth, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.studentid AS StudentId,
                COALESCE(s.form_no, '') AS FormNo,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(s.date_of_birth, '') AS DateOfBirth,
                COALESCE(c.coursename, s.course_enrolled, '') AS CourseName,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                s.path AS PhotoPath,
                COALESCE(s.isshow, FALSE) AS IsShow,
                COALESCE(s.isadmit, FALSE) AS IsAdmit,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow
            FROM dbprecious.student_form s
            LEFT JOIN dbprecious.course c ON c.courseid = s.courseid
            WHERE LOWER(s.candidate_name) = LOWER(@CandidateName)
              AND s.date_of_birth = @DateOfBirth
            ORDER BY s.studentid DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StudentVerificationRecord>(
            new CommandDefinition(sql, new { CandidateName = candidateName, DateOfBirth = dateOfBirth }, cancellationToken: cancellationToken));
    }

    public async Task<StudentVerificationRecord?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.studentid AS StudentId,
                COALESCE(s.form_no, '') AS FormNo,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(s.date_of_birth, '') AS DateOfBirth,
                COALESCE(c.coursename, s.course_enrolled, '') AS CourseName,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                s.path AS PhotoPath,
                COALESCE(s.isshow, FALSE) AS IsShow,
                COALESCE(s.isadmit, FALSE) AS IsAdmit,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow
            FROM dbprecious.student_form s
            LEFT JOIN dbprecious.course c ON c.courseid = s.courseid
            WHERE s.studentid = @StudentId
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StudentVerificationRecord>(
            new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken));
    }

    public async Task<PublicResultRecord?> FindPublishedResultByRollNoAsync(string rollNo, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                r.resultid AS ResultId,
                COALESCE(r.studentid, 0) AS StudentId,
                COALESCE(r.rollno, s.rollno, '') AS RollNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(r.coursename, '') AS CourseName,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                r.total AS Total,
                r.percentage AS Percentage,
                r.divisions AS Divisions,
                r.m2 AS PublishFlag,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow
            FROM dbprecious.result r
            LEFT JOIN dbprecious.student_form s ON s.studentid = r.studentid
            WHERE LOWER(COALESCE(r.rollno, s.rollno)) = LOWER(@RollNo)
            ORDER BY r.resultid DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<PublicResultRecord>(
            new CommandDefinition(sql, new { RollNo = rollNo }, cancellationToken: cancellationToken));
    }

    public async Task<HardwareStatusRecord?> FindHardwareStatusByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                date AS Date,
                hid AS Hid,
                customername AS CustomerName,
                productitemname AS ProductItemName,
                problem AS Problem,
                amountcharged AS AmountCharged,
                amountreceived AS AmountReceived,
                dueamount AS DueAmount,
                productstatus AS ProductStatus,
                warrantystatus AS WarrantyStatus,
                deliverydate AS DeliveryDate,
                remark AS Remark
            FROM dbprecious.hardwareservice
            WHERE id = @Id
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<HardwareStatusRecord>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateFranchiseeApplicationAsync(CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.franch (
                franchisename, institutename, mobileno, alternatemobile, fathername,
                address, homeaddress, sid, cid, vid,
                lastqualification, technicalqualification,
                noofcomputers, noofclassroom, nooflabroom, noofemployees,
                directorcabin, counselorcabin, watertape, toileturinary,
                dateoffranchisee, addeddate, role, isactive
            )
            VALUES (
                @FranchiseName, @InstituteName, @MobileNo, @AlternateMobile, @FatherName,
                @OfficeAddress, @HomeAddress, @StateId, @CityId, @VillageId,
                @LastQualification, @TechnicalQualification,
                @NoOfComputers, @NoOfClassRoom, @NoOfLabRoom, @NoOfEmployees,
                @DirectorCabin, @CounselorCabin, @WaterTap, @ToiletUrinary,
                TO_CHAR(NOW(), 'YYYY-MM-DD'), NOW(), 'Franchisee', FALSE
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }
}
