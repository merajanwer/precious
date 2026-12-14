using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class FranchiseeWalletRepository : IFranchiseeWalletRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public FranchiseeWalletRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<FranchiseeAccountEntity>> GetFranchiseesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                f.id AS Id,
                COALESCE(f.franchiseecode, '') AS FranchiseeCode,
                COALESCE(f.franchisename, '') AS FranchiseName,
                COALESCE(f.institutename, '') AS InstituteName,
                COALESCE(f.mobileno, '') AS MobileNo,
                COALESCE(f.address, '') AS Address,
                COALESCE(f.username, '') AS Username,
                COALESCE(f.role, 'Franchisee') AS Role,
                COALESCE(f.isactive, FALSE) AS IsActive,
                f.vid AS VillageId,
                v.villagename AS VillageName,
                c.cityname AS CityName,
                s.state AS StateName,
                COALESCE((
                    SELECT COALESCE(SUM(w.walletamount), 0) - COALESCE(SUM(w.deductamount), 0)
                    FROM public.deduct_result_amount_for_franchisee w
                    WHERE w.franchiseeid = f.id
                ), 0) AS WalletBalance
            FROM dbprecious.franch f
            LEFT JOIN dbprecious.village v ON v.vid = f.vid
            LEFT JOIN dbprecious.city c ON c.cid = f.cid
            LEFT JOIN dbprecious.state s ON s.id = f.sid
            ORDER BY f.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<FranchiseeAccountEntity>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<bool> SetFranchiseeStatusAsync(int franchiseeId, bool isActive, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE dbprecious.franch SET isactive = @IsActive WHERE id = @FranchiseeId;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { FranchiseeId = franchiseeId, IsActive = isActive }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<FranchiseeCourseFeeEntity?> GetCourseFeesAsync(int franchiseeId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(franchiseeid, 0) AS FranchiseeId,
                COALESCE(threemonths, 0) AS ThreeMonths,
                COALESCE(sixmonths, 0) AS SixMonths,
                COALESCE(ninemonths, 0) AS NineMonths,
                COALESCE(twelvemonth, 0) AS TwelveMonth,
                COALESCE(fifteenmonths, 0) AS FifteenMonths,
                COALESCE(eighteenmonths, 0) AS EighteenMonths,
                remark AS Remark,
                addeddate AS AddedDate
            FROM public.set_course_amount_for_franchisee
            WHERE franchiseeid = @FranchiseeId
            ORDER BY id DESC
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<FranchiseeCourseFeeEntity>(
            new CommandDefinition(sql, new { FranchiseeId = franchiseeId }, cancellationToken: cancellationToken));
    }

    public async Task SaveCourseFeesAsync(int franchiseeId, FranchiseeCourseFeeRequest request, CancellationToken cancellationToken = default)
    {
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        using var tx = conn.BeginTransaction();

        await conn.ExecuteAsync(
            new CommandDefinition("UPDATE public.set_course_amount_for_franchisee SET isactive = FALSE WHERE franchiseeid = @FranchiseeId;",
                new { FranchiseeId = franchiseeId }, tx, cancellationToken: cancellationToken));

        await conn.ExecuteAsync(new CommandDefinition("""
            INSERT INTO public.set_course_amount_for_franchisee (
                franchiseeid, threemonths, sixmonths, ninemonths, twelvemonth,
                fifteenmonths, eighteenmonths, addeddate, isactive, remark
            )
            VALUES (
                @FranchiseeId, @ThreeMonths, @SixMonths, @NineMonths, @TwelveMonth,
                @FifteenMonths, @EighteenMonths, NOW(), TRUE, @Remark
            );
            """, new
        {
            FranchiseeId = franchiseeId,
            request.ThreeMonths,
            request.SixMonths,
            request.NineMonths,
            request.TwelveMonth,
            request.FifteenMonths,
            request.EighteenMonths,
            request.Remark
        }, tx, cancellationToken: cancellationToken));

        tx.Commit();
    }

    public async Task<long> GetWalletBalanceAsync(int franchiseeId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT COALESCE(SUM(walletamount), 0) - COALESCE(SUM(deductamount), 0)
            FROM public.deduct_result_amount_for_franchisee
            WHERE franchiseeid = @FranchiseeId;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<long>(new CommandDefinition(sql, new { FranchiseeId = franchiseeId }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<WalletLedgerEntryEntity>> GetWalletLedgerAsync(int? franchiseeId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                w.id AS Id,
                COALESCE(w.franchiseeid, 0) AS FranchiseeId,
                COALESCE(f.franchisename, f.institutename, '') AS FranchiseName,
                w.walletamount AS WalletAmount,
                w.deductamount AS DeductAmount,
                w.studentid AS StudentId,
                s.candidate_name AS StudentName,
                w.remark AS Remark,
                COALESCE(w.isactive, FALSE) AS IsActive,
                w.addeddate AS AddedDate
            FROM public.deduct_result_amount_for_franchisee w
            LEFT JOIN dbprecious.franch f ON f.id = w.franchiseeid
            LEFT JOIN dbprecious.student_form s ON s.studentid = w.studentid
            WHERE (@FranchiseeId IS NULL OR w.franchiseeid = @FranchiseeId)
            ORDER BY w.id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<WalletLedgerEntryEntity>(
            new CommandDefinition(sql, new { FranchiseeId = franchiseeId }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> AddWalletCreditAsync(int franchiseeId, long amount, string remark, bool isActive, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO public.deduct_result_amount_for_franchisee (
                franchiseeid, walletamount, addeddate, isactive, remark
            )
            VALUES (
                @FranchiseeId, @Amount, NOW(), @IsActive, @Remark
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            FranchiseeId = franchiseeId,
            Amount = amount,
            IsActive = isActive,
            Remark = remark
        }, cancellationToken: cancellationToken));
    }

    public async Task<int> AddWalletDebitAsync(int franchiseeId, long amount, long? studentId, string remark, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO public.deduct_result_amount_for_franchisee (
                franchiseeid, deductamount, studentid, addeddate, isactive, remark
            )
            VALUES (
                @FranchiseeId, @Amount, @StudentId, NOW(), TRUE, @Remark
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, new
        {
            FranchiseeId = franchiseeId,
            Amount = amount,
            StudentId = studentId,
            Remark = remark
        }, cancellationToken: cancellationToken));
    }
}
