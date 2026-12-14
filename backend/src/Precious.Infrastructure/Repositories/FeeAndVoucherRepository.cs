using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class FeeAndVoucherRepository : IFeeAndVoucherRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public FeeAndVoucherRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<AccountHeadEntity>> GetAccountHeadsAsync(int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT account_id AS AccountId, COALESCE(name, '') AS Name, fid AS Fid
            FROM dbprecious.accounthead
            WHERE (@Fid IS NULL OR fid = @Fid OR fid IS NULL)
            ORDER BY account_id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<AccountHeadEntity>(new CommandDefinition(sql, new { Fid = fid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateAccountHeadAsync(string name, int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.accounthead (name, fid)
            VALUES (@Name, @Fid)
            RETURNING account_id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new { Name = name, Fid = fid }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ExpenseVoucherEntity>> GetExpenseVouchersAsync(int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                e.voucherno AS VoucherNo,
                e.date1 AS Date1,
                COALESCE(e.paidrs, 0) AS PaidRs,
                COALESCE(e.payby, '') AS PayBy,
                COALESCE(e.rsinword, '') AS RsInword,
                COALESCE(e.narratin, '') AS Narration,
                e.fid AS Fid,
                e.accountheadid AS AccountHeadId,
                a.name AS AccountHeadName
            FROM dbprecious.expencevoucher e
            LEFT JOIN dbprecious.accounthead a ON a.account_id = e.accountheadid
            WHERE (@Fid IS NULL OR e.fid = @Fid)
            ORDER BY e.voucherno DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<ExpenseVoucherEntity>(new CommandDefinition(sql, new { Fid = fid }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateExpenseVoucherAsync(CreateExpenseVoucherRequest request, int? fid, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.expencevoucher (date1, paidrs, payby, rsinword, narratin, fid, accountheadid)
            VALUES (COALESCE(@Date1, NOW()), @PaidRs, @PayBy, @RsInword, @Narration, @Fid, @AccountHeadId)
            RETURNING voucherno;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new
        {
            request.Date1,
            request.PaidRs,
            request.PayBy,
            request.RsInword,
            request.Narration,
            Fid = fid,
            request.AccountHeadId
        }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<FeePaymentPlanEntity>> GetFeePlansAsync(int? centerVillageId, long? studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                p.ffpid AS FfpId,
                COALESCE(p.studentid, 0) AS StudentId,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(p.feeinstallment, '') AS FeeInstallment,
                p.feedate AS FeeDate
            FROM dbprecious.feespaymentplaned p
            INNER JOIN dbprecious.student_form s ON s.studentid = p.studentid
            WHERE (@CenterVillageId IS NULL OR s.fvid = @CenterVillageId)
              AND (@StudentId IS NULL OR p.studentid = @StudentId)
            ORDER BY p.feedate ASC, p.ffpid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<FeePaymentPlanEntity>(
            new CommandDefinition(sql, new { CenterVillageId = centerVillageId, StudentId = studentId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateFeePlanAsync(CreateFeePlanRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.feespaymentplaned (studentid, feeinstallment, feedate)
            VALUES (@StudentId, @FeeInstallment, @FeeDate)
            RETURNING ffpid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<FeeReceiptEntity>> GetFeeReceiptsAsync(int? centerVillageId, long? studentId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                r.feereceiptid AS FeeReceiptId,
                COALESCE(r.studentid, 0) AS StudentId,
                COALESCE(s.candidate_name, '') AS CandidateName,
                COALESCE(s.rollno, '') AS RollNo,
                COALESCE(c.coursename, s.course_enrolled, '') AS CourseName,
                COALESCE(r.cash_cheque, '') AS CashCheque,
                r.date1 AS Date1,
                r.feesmonth AS FeesMonth,
                COALESCE(r.admissionregfee, 0) AS AdmissionRegFee,
                COALESCE(r.cautiondeposit, 0) AS CautionDeposit,
                COALESCE(r.lumpsumfee, 0) AS LumpsumFee,
                COALESCE(r.downpayment, 0) AS Downpayment,
                COALESCE(r.installmentno, 0) AS InstallmentNo,
                COALESCE(r.othermaterial, 0) AS OtherMaterial,
                COALESCE(r.latefee, 0) AS LateFee,
                COALESCE(r.total, 0) AS Total,
                COALESCE(r.saletax, 0) AS SaleTax,
                COALESCE(r.grandtotal, 0) AS GrandTotal,
                COALESCE(r.remark, '') AS Remark
            FROM dbprecious.feereceiptcollection r
            INNER JOIN dbprecious.student_form s ON s.studentid = r.studentid
            LEFT JOIN dbprecious.course c ON c.courseid = s.courseid
            WHERE (@CenterVillageId IS NULL OR s.fvid = @CenterVillageId)
              AND (@StudentId IS NULL OR r.studentid = @StudentId)
            ORDER BY r.feereceiptid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<FeeReceiptEntity>(
            new CommandDefinition(sql, new { CenterVillageId = centerVillageId, StudentId = studentId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<long> CreateFeeReceiptAsync(CreateFeeReceiptRequest request, long total, decimal grandTotal, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.feereceiptcollection (
                cash_cheque, date1, feesmonth, admissionregfee, cautiondeposit,
                lumpsumfee, downpayment, installmentno, othermaterial, latefee,
                total, amountrs, saletax, grandtotal, remark, studentid
            )
            VALUES (
                @CashCheque, COALESCE(@Date1, NOW()), COALESCE(@FeesMonth, NOW()), @AdmissionRegFee, @CautionDeposit,
                @LumpsumFee, @Downpayment, @InstallmentNo, @OtherMaterial, @LateFee,
                @Total, @Total, @SaleTax, @GrandTotal, @Remark, @StudentId
            )
            RETURNING feereceiptid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new
        {
            request.CashCheque,
            request.Date1,
            request.FeesMonth,
            request.AdmissionRegFee,
            request.CautionDeposit,
            request.LumpsumFee,
            request.Downpayment,
            request.InstallmentNo,
            request.OtherMaterial,
            request.LateFee,
            Total = total,
            request.SaleTax,
            GrandTotal = grandTotal,
            request.Remark,
            request.StudentId
        }, cancellationToken: cancellationToken));
    }
}
