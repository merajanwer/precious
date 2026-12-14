using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class StockRepository : IStockRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public StockRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<StockBookEntity>> GetBooksAsync(int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(bookname, '') AS BookName,
                COALESCE(description1, '') AS Description1,
                COALESCE(balance, 0) AS Balance,
                fid AS Fid,
                addeddate AS AddedDate,
                COALESCE(isactive, TRUE) AS IsActive
            FROM dbprecious.stockbook
            WHERE (@Fid IS NULL OR fid = @Fid OR fid IS NULL)
            ORDER BY id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<StockBookEntity>(new CommandDefinition(sql, new { Fid = fid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<StockBookEntity?> GetBookByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id AS Id, COALESCE(bookname, '') AS BookName, COALESCE(description1, '') AS Description1,
                   COALESCE(balance, 0) AS Balance, fid AS Fid, addeddate AS AddedDate, COALESCE(isactive, TRUE) AS IsActive
            FROM dbprecious.stockbook
            WHERE id = @Id
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<StockBookEntity>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateBookAsync(CreateStockBookRequest request, int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.stockbook (bookname, description1, balance, fid, addeddate, isactive)
            VALUES (@BookName, @Description1, @InitialBalance, @Fid, NOW(), TRUE)
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            request.BookName,
            request.Description1,
            request.InitialBalance,
            Fid = fid
        }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<StockReceiveEntity>> GetReceivesAsync(int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT r.id AS Id, r.date1 AS Date1, COALESCE(r.receivedqty, 0) AS ReceivedQty,
                   COALESCE(r.remarkany, '') AS RemarkAny, r.fid AS Fid, COALESCE(r.bid, 0) AS Bid,
                   b.bookname AS BookName
            FROM dbprecious.stockreceive r
            LEFT JOIN dbprecious.stockbook b ON b.id = r.bid
            WHERE (@Fid IS NULL OR r.fid = @Fid)
            ORDER BY r.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<StockReceiveEntity>(new CommandDefinition(sql, new { Fid = fid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<IReadOnlyList<StockIssueEntity>> GetIssuesAsync(int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT i.id AS Id, i.date1 AS Date1, i.stuid AS StudentId, s.candidate_name AS StudentName,
                   COALESCE(i.issuedqty, 0) AS IssuedQty, COALESCE(i.remarkifany, '') AS RemarkIfAny,
                   i.fid AS Fid, COALESCE(i.bid, 0) AS Bid, b.bookname AS BookName
            FROM dbprecious.stockissue i
            LEFT JOIN dbprecious.stockbook b ON b.id = i.bid
            LEFT JOIN dbprecious.student_form s ON s.studentid = i.stuid
            WHERE (@Fid IS NULL OR i.fid = @Fid)
            ORDER BY i.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<StockIssueEntity>(new CommandDefinition(sql, new { Fid = fid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> ReceiveStockAsync(StockReceiveRequest request, int? fid, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        var receiveId = await conn.ExecuteScalarAsync<long>(new CommandDefinition("""
            INSERT INTO dbprecious.stockreceive (date1, receivedqty, remarkany, fid, bid)
            VALUES (NOW(), @ReceivedQty, @RemarkAny, @Fid, @BookId)
            RETURNING id;
            """, new { request.ReceivedQty, request.RemarkAny, Fid = fid, request.BookId }, tx, cancellationToken: cancellationToken));

        await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE dbprecious.stockbook
            SET balance = COALESCE(balance, 0) + @ReceivedQty
            WHERE id = @BookId;
            """, new { request.ReceivedQty, request.BookId }, tx, cancellationToken: cancellationToken));

        tx.Commit();
        return receiveId;
    }

    public async Task<int> IssueStockAsync(StockIssueRequest request, int? fid, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        var issueId = await conn.ExecuteScalarAsync<int>(new CommandDefinition("""
            INSERT INTO dbprecious.stockissue (date1, studentid, stuid, issuedqty, remarkifany, fid, bid)
            VALUES (NOW(), @StudentId, @StudentId, @IssuedQty, @RemarkIfAny, @Fid, @BookId)
            RETURNING id;
            """, new { request.StudentId, request.IssuedQty, request.RemarkIfAny, Fid = fid, request.BookId }, tx, cancellationToken: cancellationToken));

        await conn.ExecuteAsync(new CommandDefinition("""
            UPDATE dbprecious.stockbook
            SET balance = COALESCE(balance, 0) - @IssuedQty
            WHERE id = @BookId;
            """, new { request.IssuedQty, request.BookId }, tx, cancellationToken: cancellationToken));

        tx.Commit();
        return issueId;
    }
}

public sealed class HrPayrollRepository : IHrPayrollRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public HrPayrollRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<EmployeeEntity>> GetEmployeesAsync(int? centerVillageId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(employeenumber, '') AS EmployeeNumber,
                COALESCE(employeename, '') AS EmployeeName,
                COALESCE(fathersname, '') AS FathersName,
                COALESCE(dateofbirth, '') AS DateOfBirth,
                COALESCE(completeaddress, '') AS CompleteAddress,
                COALESCE(contactnumber, '') AS ContactNumber,
                COALESCE(emailid, '') AS EmailId,
                COALESCE(designation, '') AS Designation,
                COALESCE(salarypermonth, '') AS SalaryPerMonth,
                COALESCE(jobtype, '') AS JobType,
                dateofjoining AS DateOfJoining,
                COALESCE(isactive, FALSE) AS IsActive,
                vid AS Vid
            FROM dbprecious.employeeregistration
            WHERE (@CenterVillageId IS NULL OR vid = @CenterVillageId)
            ORDER BY id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<EmployeeEntity>(new CommandDefinition(sql, new { CenterVillageId = centerVillageId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateEmployeeAsync(UpsertEmployeeRequest request, int? vid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.employeeregistration (
                employeenumber, employeename, fathersname, dateofbirth, completeaddress,
                contactnumber, emailid, designation, salarypermonth, jobtype,
                dateofjoining, isactive, addeddate, vid
            )
            VALUES (
                @EmployeeNumber, @EmployeeName, @FathersName, @DateOfBirth, @CompleteAddress,
                @ContactNumber, @EmailId, @Designation, @SalaryPerMonth, @JobType,
                COALESCE(@DateOfJoining, NOW()), @IsActive, NOW(), @Vid
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new
        {
            request.EmployeeNumber,
            request.EmployeeName,
            request.FathersName,
            request.DateOfBirth,
            request.CompleteAddress,
            request.ContactNumber,
            request.EmailId,
            request.Designation,
            request.SalaryPerMonth,
            request.JobType,
            request.DateOfJoining,
            request.IsActive,
            Vid = vid
        }, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateEmployeeAsync(long id, UpsertEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.employeeregistration
            SET employeenumber = @EmployeeNumber,
                employeename = @EmployeeName,
                fathersname = @FathersName,
                dateofbirth = @DateOfBirth,
                completeaddress = @CompleteAddress,
                contactnumber = @ContactNumber,
                emailid = @EmailId,
                designation = @Designation,
                salarypermonth = @SalaryPerMonth,
                jobtype = @JobType,
                isactive = @IsActive
            WHERE id = @Id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new
        {
            Id = id,
            request.EmployeeNumber,
            request.EmployeeName,
            request.FathersName,
            request.DateOfBirth,
            request.CompleteAddress,
            request.ContactNumber,
            request.EmailId,
            request.Designation,
            request.SalaryPerMonth,
            request.JobType,
            request.IsActive
        }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<EmployeeSalaryEntity>> GetSalariesAsync(int? centerVillageId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                s.id AS Id,
                COALESCE(s.fid, 0) AS EmployeeId,
                e.employeename AS EmployeeName,
                COALESCE(s.basicsalary, 0) AS BasicSalary,
                COALESCE(s.hra, 0) AS Hra,
                COALESCE(s.da, 0) AS Da,
                COALESCE(s.ta, 0) AS Ta,
                COALESCE(s.abscut, 0) AS AbsCut,
                COALESCE(s.bonuspay, 0) AS BonusPay,
                COALESCE(s.conveyanceallowance, 0) AS ConveyanceAllowance,
                COALESCE(s.medicalallowance, 0) AS MedicalAllowance,
                COALESCE(s.pfdeduction, 0) AS PfDeduction,
                COALESCE(s.foodingallowance, 0) AS FoodingAllowance,
                COALESCE(s.tax, 0) AS Tax,
                COALESCE(s.grosspay, 0) AS GrossPay,
                COALESCE(s.paymentmode, '') AS PaymentMode,
                COALESCE(s.remark, '') AS Remark,
                s.addeddate AS AddedDate
            FROM dbprecious.employeesalary s
            INNER JOIN dbprecious.employeeregistration e ON e.id = s.fid
            WHERE COALESCE(s.isdeleted, FALSE) = FALSE
              AND (@CenterVillageId IS NULL OR e.vid = @CenterVillageId)
            ORDER BY s.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<EmployeeSalaryEntity>(new CommandDefinition(sql, new { CenterVillageId = centerVillageId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> PaySalaryAsync(PayEmployeeSalaryRequest request, long grossPay, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.employeesalary (
                basicsalary, hra, da, ta, abscut, bonuspay, conveyanceallowance,
                medicalallowance, pfdeduction, foodingallowance, tax, grosspay,
                fid, addeddate, isdeleted, paymentmode, remark
            )
            VALUES (
                @BasicSalary, @Hra, @Da, @Ta, @AbsCut, @BonusPay, @ConveyanceAllowance,
                @MedicalAllowance, @PfDeduction, @FoodingAllowance, @Tax, @GrossPay,
                @EmployeeId, NOW(), FALSE, @PaymentMode, @Remark
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            request.BasicSalary,
            request.Hra,
            request.Da,
            request.Ta,
            request.AbsCut,
            request.BonusPay,
            request.ConveyanceAllowance,
            request.MedicalAllowance,
            request.PfDeduction,
            request.FoodingAllowance,
            request.Tax,
            GrossPay = grossPay,
            request.EmployeeId,
            request.PaymentMode,
            request.Remark
        }, cancellationToken: cancellationToken));
    }
}
