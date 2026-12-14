using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class StudentRepository : IStudentRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StudentRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(StudentFilterQuery query, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.studentid AS StudentId,
                COALESCE(s.form_no, '') AS FormNo,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(s.serialno, '') AS SerialNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(s.date_of_birth, '') AS DateOfBirth,
                COALESCE(s.student_home_no, '') AS StudentHomeNo,
                COALESCE(c.coursename, s.course_enrolled, '') AS CourseEnrolled,
                s.courseid AS CourseId,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                COALESCE(s.total_fee, '') AS TotalFee,
                s.fvid AS Fvid,
                v.villagename AS CenterName,
                COALESCE(s.isshow, FALSE) AS IsShow,
                COALESCE(s.isadmit, FALSE) AS IsAdmit,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow,
                s.admistiondate AS AdmissionDate
            FROM dbprecious.student_form s
            LEFT JOIN dbprecious.course c ON c.courseid = s.courseid
            LEFT JOIN dbprecious.village v ON v.vid = s.fvid
            WHERE (@CenterVillageId IS NULL OR s.fvid = @CenterVillageId)
              AND (@CourseId IS NULL OR s.courseid = @CourseId)
              AND (@IsVerified IS NULL OR COALESCE(s.isshow, FALSE) = @IsVerified)
              AND (@Search IS NULL
                   OR s.candidate_name ILIKE '%' || @Search || '%'
                   OR s.rollno ILIKE '%' || @Search || '%'
                   OR s.form_no ILIKE '%' || @Search || '%'
                   OR s.student_home_no ILIKE '%' || @Search || '%')
            ORDER BY s.studentid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<StudentSummaryRecord>(new CommandDefinition(sql, new
        {
            query.CenterVillageId,
            query.CourseId,
            query.IsVerified,
            Search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search
        }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<StudentDetailRecord?> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.studentid AS StudentId,
                COALESCE(s.form_no, '') AS FormNo,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(s.serialno, '') AS SerialNo,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.father_name, '') AS FatherName,
                COALESCE(s.mother_name, s.mothername, '') AS MotherName,
                COALESCE(s.date_of_birth, '') AS DateOfBirth,
                COALESCE(s.gender, '') AS Gender,
                COALESCE(s.religion, '') AS Religion,
                COALESCE(s.category, '') AS Category,
                COALESCE(s.email, '') AS Email,
                COALESCE(s.permanent_address, '') AS PermanentAddress,
                COALESCE(s.postel_address, '') AS PostalAddress,
                COALESCE(s.student_home_no, '') AS StudentHomeNo,
                COALESCE(s.father_mob, '') AS FatherMob,
                COALESCE(s.educational_qualification, '') AS EducationalQualification,
                COALESCE(s.computer_skills, '') AS ComputerSkills,
                COALESCE(s.highschoolyear, '') AS HighSchoolYear,
                COALESCE(s.interyear, '') AS InterYear,
                s.courseid AS CourseId,
                COALESCE(c.coursename, s.course_enrolled, '') AS CourseEnrolled,
                COALESCE(s.semester, '') AS Semester,
                COALESCE(s.noofmonths, '') AS NoOfMonths,
                COALESCE(s.periodfromto, '') AS PeriodFromTo,
                COALESCE(s.total_fee, '') AS TotalFee,
                COALESCE(s.reg_fee_paid, '') AS RegFeePaid,
                COALESCE(s.down_payment_paid, '') AS DownPaymentPaid,
                COALESCE(s.no_of_installments, '') AS NoOfInstallments,
                COALESCE(s.monthly_installment, '') AS MonthlyInstallment,
                COALESCE(s.remark, '') AS Remark,
                s.id AS StateId,
                s.cid AS CityId,
                s.vid AS VillageId,
                s.fid AS Fid,
                s.fcid AS Fcid,
                s.fvid AS Fvid,
                v.villagename AS CenterName,
                ct.cityname AS CityName,
                st.state AS StateName,
                COALESCE(s.isshow, FALSE) AS IsShow,
                COALESCE(s.isadmit, FALSE) AS IsAdmit,
                COALESCE(s.isprojectshow, FALSE) AS IsProjectShow,
                s.admistiondate AS AdmissionDate
            FROM dbprecious.student_form s
            LEFT JOIN dbprecious.course c ON c.courseid = s.courseid
            LEFT JOIN dbprecious.village v ON v.vid = s.fvid
            LEFT JOIN dbprecious.city ct ON ct.cid = s.fcid
            LEFT JOIN dbprecious.state st ON st.id = s.fid
            WHERE s.studentid = @StudentId
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StudentDetailRecord>(
            new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken));
    }

    public async Task<long> GetNextStudentSequenceAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COALESCE(MAX(studentid), 0) + 1 FROM dbprecious.student_form;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    public async Task<long> CreateStudentAsync(
        UpsertStudentRequest request,
        string courseName,
        string formNo,
        string rollNo,
        string serialNo,
        string passwordHash,
        bool isShow,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.student_form (
                form_no, candidate_name, father_name, mother_name, date_of_birth,
                gender, religion, category, email, permanent_address, postel_address,
                student_home_no, father_mob, educational_qualification, computer_skills,
                highschoolyear, interyear, courseid, course_enrolled, semester, noofmonths,
                periodfromto, total_fee, reg_fee_paid, down_payment_paid, no_of_installments,
                monthly_installment, remark, id, cid, vid, fid, fcid, fvid,
                rollno, serialno, password_hash, dateofadd, admistiondate, isshow, isadmit, isprojectshow
            )
            VALUES (
                @FormNo, UPPER(@CandidateName), UPPER(@FatherName), UPPER(@MotherName), @DateOfBirth,
                @Gender, @Religion, @Category, UPPER(@Email), UPPER(@PermanentAddress), UPPER(@PostalAddress),
                @StudentHomeNo, @FatherMob, @EducationalQualification, UPPER(@ComputerSkills),
                @HighSchoolYear, @InterYear, @CourseId, UPPER(@CourseName), UPPER(@Semester), @NoOfMonths,
                UPPER(@PeriodFromTo), @TotalFee, @RegFeePaid, @DownPaymentPaid, @NoOfInstallments,
                @MonthlyInstallment, @Remark, @StateId, @CityId, @VillageId, @Fid, @Fcid, @Fvid,
                @RollNo, @SerialNo, @PasswordHash, TO_CHAR(NOW(), 'DD/Mon/YYYY'), NOW(), @IsShow, FALSE, FALSE
            )
            RETURNING studentid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new
        {
            FormNo = formNo,
            request.CandidateName,
            request.FatherName,
            request.MotherName,
            request.DateOfBirth,
            request.Gender,
            request.Religion,
            request.Category,
            request.Email,
            request.PermanentAddress,
            request.PostalAddress,
            request.StudentHomeNo,
            request.FatherMob,
            request.EducationalQualification,
            request.ComputerSkills,
            request.HighSchoolYear,
            request.InterYear,
            request.CourseId,
            CourseName = courseName,
            request.Semester,
            request.NoOfMonths,
            request.PeriodFromTo,
            request.TotalFee,
            request.RegFeePaid,
            request.DownPaymentPaid,
            request.NoOfInstallments,
            request.MonthlyInstallment,
            request.Remark,
            request.StateId,
            request.CityId,
            request.VillageId,
            request.Fid,
            request.Fcid,
            request.Fvid,
            RollNo = rollNo,
            SerialNo = serialNo,
            PasswordHash = passwordHash,
            IsShow = isShow
        }, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateStudentAsync(long studentId, UpsertStudentRequest request, string courseName, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.student_form
            SET candidate_name = UPPER(@CandidateName),
                father_name = UPPER(@FatherName),
                mother_name = UPPER(@MotherName),
                date_of_birth = @DateOfBirth,
                gender = @Gender,
                religion = @Religion,
                category = @Category,
                email = UPPER(@Email),
                permanent_address = UPPER(@PermanentAddress),
                postel_address = UPPER(@PostalAddress),
                student_home_no = @StudentHomeNo,
                father_mob = @FatherMob,
                educational_qualification = @EducationalQualification,
                computer_skills = UPPER(@ComputerSkills),
                highschoolyear = @HighSchoolYear,
                interyear = @InterYear,
                courseid = @CourseId,
                course_enrolled = UPPER(@CourseName),
                semester = UPPER(@Semester),
                noofmonths = @NoOfMonths,
                periodfromto = UPPER(@PeriodFromTo),
                total_fee = @TotalFee,
                reg_fee_paid = @RegFeePaid,
                down_payment_paid = @DownPaymentPaid,
                no_of_installments = @NoOfInstallments,
                monthly_installment = @MonthlyInstallment,
                remark = @Remark,
                id = @StateId,
                cid = @CityId,
                vid = @VillageId,
                fid = @Fid,
                fcid = @Fcid,
                fvid = @Fvid
            WHERE studentid = @StudentId;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var affected = await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            StudentId = studentId,
            request.CandidateName,
            request.FatherName,
            request.MotherName,
            request.DateOfBirth,
            request.Gender,
            request.Religion,
            request.Category,
            request.Email,
            request.PermanentAddress,
            request.PostalAddress,
            request.StudentHomeNo,
            request.FatherMob,
            request.EducationalQualification,
            request.ComputerSkills,
            request.HighSchoolYear,
            request.InterYear,
            request.CourseId,
            CourseName = courseName,
            request.Semester,
            request.NoOfMonths,
            request.PeriodFromTo,
            request.TotalFee,
            request.RegFeePaid,
            request.DownPaymentPaid,
            request.NoOfInstallments,
            request.MonthlyInstallment,
            request.Remark,
            request.StateId,
            request.CityId,
            request.VillageId,
            request.Fid,
            request.Fcid,
            request.Fvid
        }, cancellationToken: cancellationToken));
        return affected > 0;
    }

    public async Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbprecious.student_form SET isshow = @IsShow WHERE studentid = @StudentId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { StudentId = studentId, IsShow = isShow }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<bool> DeleteStudentAsync(long studentId, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.student_form WHERE studentid = @StudentId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { StudentId = studentId }, cancellationToken: cancellationToken)) > 0;
    }
}
