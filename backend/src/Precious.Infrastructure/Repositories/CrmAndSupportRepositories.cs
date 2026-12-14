using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class CrmRepository : ICrmRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CrmRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<TelecallingEntity>> GetTelecallingAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(candidatename, '') AS CandidateName,
                COALESCE(qualification, '') AS Qualification,
                COALESCE(courseoffered, '') AS CourseOffered,
                COALESCE(contactno, '') AS ContactNo,
                callingdate1 AS CallingDate1,
                response1 AS Response1,
                callingdate2 AS CallingDate2,
                response2 AS Response2,
                callingdate3 AS CallingDate3,
                response3 AS Response3,
                counslerremark AS CounslerRemark
            FROM dbprecious.tellecalling
            ORDER BY id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<TelecallingEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateTelecallingAsync(UpsertTelecallingRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.tellecalling (
                candidatename, qualification, courseoffered, contactno,
                callingdate1, response1, callingdate2, response2, callingdate3, response3, counslerremark
            )
            VALUES (
                @CandidateName, @Qualification, @CourseOffered, @ContactNo,
                @CallingDate1, @Response1, @CallingDate2, @Response2, @CallingDate3, @Response3, @CounslerRemark
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateTelecallingAsync(int id, UpsertTelecallingRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.tellecalling
            SET candidatename = @CandidateName,
                qualification = @Qualification,
                courseoffered = @CourseOffered,
                contactno = @ContactNo,
                callingdate1 = @CallingDate1,
                response1 = @Response1,
                callingdate2 = @CallingDate2,
                response2 = @Response2,
                callingdate3 = @CallingDate3,
                response3 = @Response3,
                counslerremark = @CounslerRemark
            WHERE id = @Id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            Id = id,
            request.CandidateName,
            request.Qualification,
            request.CourseOffered,
            request.ContactNo,
            request.CallingDate1,
            request.Response1,
            request.CallingDate2,
            request.Response2,
            request.CallingDate3,
            request.Response3,
            request.CounslerRemark
        }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<SeminarEntity>> GetSeminarsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                seminarid AS SeminarId,
                COALESCE(seminardate, '') AS SeminarDate,
                COALESCE(schoolname, '') AS SchoolName,
                COALESCE(candidatename, '') AS CandidateName,
                COALESCE(contactno, '') AS ContactNo,
                COALESCE(qualification, '') AS Qualification,
                COALESCE(interestedin, '') AS InterestedIn,
                COALESCE(remark, '') AS Remark
            FROM dbprecious.seminar
            ORDER BY seminarid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<SeminarEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateSeminarAsync(CreateSeminarRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.seminar (seminardate, schoolname, candidatename, contactno, qualification, interestedin, remark)
            VALUES (@SeminarDate, @SchoolName, @CandidateName, @ContactNo, @Qualification, @InterestedIn, @Remark)
            RETURNING seminarid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<LearnWithEarnEntity>> GetLwesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(employeeid, '') AS EmployeeId,
                COALESCE(nameofcandidate, '') AS NameOfCandidate,
                COALESCE(fathersname, '') AS FathersName,
                COALESCE(mobilenumber, '') AS MobileNumber,
                COALESCE(emailid, '') AS EmailId,
                COALESCE(state, '') AS State,
                dateofjoining AS DateOfJoining,
                COALESCE(remarks, '') AS Remarks
            FROM dbprecious.learnwithearn
            WHERE COALESCE(isdeleted, FALSE) = FALSE
            ORDER BY id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<LearnWithEarnEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> GetNextLwesSequenceAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT COALESCE(MAX(id), 0) + 1 FROM dbprecious.learnwithearn;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateLwesAsync(CreateLwesRequest request, string employeeCode, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.learnwithearn (
                employeeid, nameofcandidate, fathersname, mobilenumber, emailid, state,
                dateofjoining, addeddate, isdeleted, remarks
            )
            VALUES (
                @EmployeeCode, @NameOfCandidate, @FathersName, @MobileNumber, @EmailId, @State,
                NOW(), NOW(), FALSE, @Remarks
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            EmployeeCode = employeeCode,
            request.NameOfCandidate,
            request.FathersName,
            request.MobileNumber,
            request.EmailId,
            request.State,
            request.Remarks
        }, cancellationToken: cancellationToken));
    }
}

public sealed class SupportRepository : ISupportRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SupportRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<HardwareStatusRecord>> GetHardwareTicketsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id, date AS Date, hid AS Hid, customername AS CustomerName,
                productitemname AS ProductItemName, problem AS Problem,
                amountcharged AS AmountCharged, amountreceived AS AmountReceived,
                dueamount AS DueAmount, productstatus AS ProductStatus,
                warrantystatus AS WarrantyStatus, deliverydate AS DeliveryDate, remark AS Remark
            FROM dbprecious.hardwareservice
            ORDER BY id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<HardwareStatusRecord>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateHardwareTicketAsync(CreateHardwareTicketRequest request, decimal dueAmount, string hid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.hardwareservice (
                date, hid, customername, mobileno, productitemname, problem,
                amountcharged, amountreceived, dueamount, productstatus, warrantystatus, remark
            )
            VALUES (
                CURRENT_DATE, @Hid, @CustomerName, @MobileNo, @ProductItemName, @Problem,
                @AmountCharged, @AmountReceived, @DueAmount, @ProductStatus, @WarrantyStatus, @Remark
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            Hid = hid,
            request.CustomerName,
            request.MobileNo,
            request.ProductItemName,
            request.Problem,
            request.AmountCharged,
            request.AmountReceived,
            DueAmount = dueAmount,
            request.ProductStatus,
            request.WarrantyStatus,
            request.Remark
        }, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateHardwareStatusAsync(int id, string productStatus, decimal amountReceived, decimal dueAmount, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.hardwareservice
            SET productstatus = @ProductStatus,
                amountreceived = @AmountReceived,
                dueamount = @DueAmount
            WHERE id = @Id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            Id = id,
            ProductStatus = productStatus,
            AmountReceived = amountReceived,
            DueAmount = dueAmount
        }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<PlacementEntity>> GetPlacementsAsync(int? centerVillageId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                p.id AS Id,
                p.studentid AS StudentId,
                s.candidate_name AS CandidateName,
                s.rollno AS RollNo,
                p.dateofjoining AS DateOfJoining,
                COALESCE(p.companyname, '') AS CompanyName,
                COALESCE(p.workedinpost, '') AS WorkedInPost,
                COALESCE(p.salaryannum, 0) AS SalaryAnnum,
                COALESCE(p.remarkifany, '') AS RemarkIfAny,
                COALESCE(p.isactive, FALSE) AS IsActive
            FROM dbprecious.placement p
            LEFT JOIN dbprecious.student_form s ON s.studentid = p.studentid
            WHERE (@CenterVillageId IS NULL OR s.fvid = @CenterVillageId)
            ORDER BY p.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<PlacementEntity>(new CommandDefinition(sql, new { CenterVillageId = centerVillageId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreatePlacementAsync(CreatePlacementRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.placement (studentid, dateofjoining, companyname, workedinpost, salaryannum, remarkifany, isactive, addeddate)
            VALUES (@StudentId, COALESCE(@DateOfJoining, NOW()), @CompanyName, @WorkedInPost, @SalaryAnnum, @RemarkIfAny, TRUE, NOW())
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> DeletePlacementAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.placement WHERE id = @Id;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<ComplainQueryEntity>> GetComplaintsAsync(int? franchiseeId, long? studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                c.id AS Id,
                COALESCE(c.complainqueryname, '') AS ComplainQueryName,
                COALESCE(c.complaintype, '') AS ComplainType,
                c.addeddate AS AddedDate,
                COALESCE(c.isactive, FALSE) AS IsActive,
                c.studentid AS StudentId,
                s.candidate_name AS StudentName,
                c.franchiseeid AS FranchiseeId,
                f.franchisename AS FranchiseName
            FROM public.complain_query_job c
            LEFT JOIN dbprecious.student_form s ON s.studentid = c.studentid
            LEFT JOIN dbprecious.franch f ON f.id = c.franchiseeid
            WHERE COALESCE(c.isdeleted, FALSE) = FALSE
              AND (@FranchiseeId IS NULL OR c.franchiseeid = @FranchiseeId)
              AND (@StudentId IS NULL OR c.studentid = @StudentId)
            ORDER BY c.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<ComplainQueryEntity>(
            new CommandDefinition(sql, new { FranchiseeId = franchiseeId, StudentId = studentId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateComplaintAsync(CreateComplainQueryRequest request, int? franchiseeId, long? studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO public.complain_query_job (
                complainqueryname, complaintype, addeddate, isactive, isdeleted, studentid, franchiseeid
            )
            VALUES (
                @ComplainQueryName, @ComplainType, NOW(), TRUE, FALSE, @StudentId, @FranchiseeId
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            request.ComplainQueryName,
            request.ComplainType,
            StudentId = studentId,
            FranchiseeId = franchiseeId
        }, cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteComplaintAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE public.complain_query_job SET isdeleted = TRUE WHERE id = @Id;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)) > 0;
    }
}
