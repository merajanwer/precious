using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Application.Services;

public interface IStockService
{
    Task<IReadOnlyList<StockBookEntity>> GetBooksAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<int> CreateBookAsync(CreateStockBookRequest request, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockReceiveEntity>> GetReceivesAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockIssueEntity>> GetIssuesAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string? Error, long? Id)> ReceiveStockAsync(StockReceiveRequest request, string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string? Error, int? Id)> IssueStockAsync(StockIssueRequest request, string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default);
}

public sealed class StockService : IStockService
{
    private readonly IStockRepository _repo;

    public StockService(IStockRepository repo)
    {
        _repo = repo;
    }

    public Task<IReadOnlyList<StockBookEntity>> GetBooksAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _repo.GetBooksAsync(callerRole == AppRoles.Franchisee ? callerFranchiseeId : null, cancellationToken);

    public Task<int> CreateBookAsync(CreateStockBookRequest request, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _repo.CreateBookAsync(request, callerFranchiseeId, cancellationToken);

    public Task<IReadOnlyList<StockReceiveEntity>> GetReceivesAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _repo.GetReceivesAsync(callerRole == AppRoles.Franchisee ? callerFranchiseeId : null, cancellationToken);

    public Task<IReadOnlyList<StockIssueEntity>> GetIssuesAsync(string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
        => _repo.GetIssuesAsync(callerRole == AppRoles.Franchisee ? callerFranchiseeId : null, cancellationToken);

    public async Task<(bool Succeeded, string? Error, long? Id)> ReceiveStockAsync(StockReceiveRequest request, string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
    {
        var book = await _repo.GetBookByIdAsync(request.BookId, cancellationToken);
        if (book is null)
            return (false, "Stock book item not found.", null);

        if (callerRole == AppRoles.Franchisee && book.Fid != callerFranchiseeId)
            return (false, "Access denied for this stock item.", null);

        var id = await _repo.ReceiveStockAsync(request, callerFranchiseeId, cancellationToken);
        return (true, null, id);
    }

    public async Task<(bool Succeeded, string? Error, int? Id)> IssueStockAsync(StockIssueRequest request, string callerRole, int? callerFranchiseeId, CancellationToken cancellationToken = default)
    {
        var book = await _repo.GetBookByIdAsync(request.BookId, cancellationToken);
        if (book is null)
            return (false, "Stock book item not found.", null);

        if (callerRole == AppRoles.Franchisee && book.Fid != callerFranchiseeId)
            return (false, "Access denied for this stock item.", null);

        if (book.Balance < request.IssuedQty)
            return (false, $"Insufficient stock balance (Available: {book.Balance}, Requested: {request.IssuedQty}).", null);

        var id = await _repo.IssueStockAsync(request, callerFranchiseeId, cancellationToken);
        return (true, null, id);
    }
}

public interface IHrPayrollService
{
    Task<IReadOnlyList<EmployeeEntity>> GetEmployeesAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default);
    Task<long> CreateEmployeeAsync(UpsertEmployeeRequest request, int? callerVillageId, CancellationToken cancellationToken = default);
    Task<bool> UpdateEmployeeAsync(long id, UpsertEmployeeRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmployeeSalaryEntity>> GetSalariesAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default);
    Task<(int SalaryId, long GrossPay)> PaySalaryAsync(PayEmployeeSalaryRequest request, CancellationToken cancellationToken = default);
}

public sealed class HrPayrollService : IHrPayrollService
{
    private readonly IHrPayrollRepository _repo;

    public HrPayrollService(IHrPayrollRepository repo)
    {
        _repo = repo;
    }

    public Task<IReadOnlyList<EmployeeEntity>> GetEmployeesAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default)
        => _repo.GetEmployeesAsync(callerRole == AppRoles.Franchisee ? callerVillageId : null, cancellationToken);

    public Task<long> CreateEmployeeAsync(UpsertEmployeeRequest request, int? callerVillageId, CancellationToken cancellationToken = default)
        => _repo.CreateEmployeeAsync(request, callerVillageId, cancellationToken);

    public Task<bool> UpdateEmployeeAsync(long id, UpsertEmployeeRequest request, CancellationToken cancellationToken = default)
        => _repo.UpdateEmployeeAsync(id, request, cancellationToken);

    public Task<IReadOnlyList<EmployeeSalaryEntity>> GetSalariesAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default)
        => _repo.GetSalariesAsync(callerRole == AppRoles.Franchisee ? callerVillageId : null, cancellationToken);

    public async Task<(int SalaryId, long GrossPay)> PaySalaryAsync(PayEmployeeSalaryRequest request, CancellationToken cancellationToken = default)
    {
        var grossPay = ComputeGrossPay(request);
        var id = await _repo.PaySalaryAsync(request, grossPay, cancellationToken);
        return (id, grossPay);
    }

    public static long ComputeGrossPay(PayEmployeeSalaryRequest r)
    {
        var earnings = r.BasicSalary + r.Hra + r.Da + r.Ta + r.BonusPay + r.ConveyanceAllowance + r.MedicalAllowance + r.FoodingAllowance;
        var deductions = r.AbsCut + r.PfDeduction + r.Tax;
        return Math.Max(0, earnings - deductions);
    }
}

public interface ICrmService
{
    Task<IReadOnlyList<TelecallingEntity>> GetTelecallingAsync(CancellationToken cancellationToken = default);
    Task<int> CreateTelecallingAsync(UpsertTelecallingRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateTelecallingAsync(int id, UpsertTelecallingRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SeminarEntity>> GetSeminarsAsync(CancellationToken cancellationToken = default);
    Task<long> CreateSeminarAsync(CreateSeminarRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearnWithEarnEntity>> GetLwesAsync(CancellationToken cancellationToken = default);
    Task<(int Id, string EmployeeCode)> CreateLwesAsync(CreateLwesRequest request, CancellationToken cancellationToken = default);
}

public sealed class CrmService : ICrmService
{
    private readonly ICrmRepository _repo;

    public CrmService(ICrmRepository repo)
    {
        _repo = repo;
    }

    public Task<IReadOnlyList<TelecallingEntity>> GetTelecallingAsync(CancellationToken cancellationToken = default)
        => _repo.GetTelecallingAsync(cancellationToken);

    public Task<int> CreateTelecallingAsync(UpsertTelecallingRequest request, CancellationToken cancellationToken = default)
        => _repo.CreateTelecallingAsync(request, cancellationToken);

    public Task<bool> UpdateTelecallingAsync(int id, UpsertTelecallingRequest request, CancellationToken cancellationToken = default)
        => _repo.UpdateTelecallingAsync(id, request, cancellationToken);

    public Task<IReadOnlyList<SeminarEntity>> GetSeminarsAsync(CancellationToken cancellationToken = default)
        => _repo.GetSeminarsAsync(cancellationToken);

    public Task<long> CreateSeminarAsync(CreateSeminarRequest request, CancellationToken cancellationToken = default)
        => _repo.CreateSeminarAsync(request, cancellationToken);

    public Task<IReadOnlyList<LearnWithEarnEntity>> GetLwesAsync(CancellationToken cancellationToken = default)
        => _repo.GetLwesAsync(cancellationToken);

    public async Task<(int Id, string EmployeeCode)> CreateLwesAsync(CreateLwesRequest request, CancellationToken cancellationToken = default)
    {
        var seq = await _repo.GetNextLwesSequenceAsync(cancellationToken);
        var code = $"EarnPC{seq:D3}";
        var id = await _repo.CreateLwesAsync(request, code, cancellationToken);
        return (id, code);
    }
}

public interface ISupportService
{
    Task<IReadOnlyList<HardwareStatusRecord>> GetHardwareTicketsAsync(CancellationToken cancellationToken = default);
    Task<(int Id, string Hid, decimal DueAmount)> CreateHardwareTicketAsync(CreateHardwareTicketRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateHardwareStatusAsync(int id, string productStatus, decimal amountCharged, decimal amountReceived, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlacementEntity>> GetPlacementsAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default);
    Task<int> CreatePlacementAsync(CreatePlacementRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletePlacementAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ComplainQueryEntity>> GetComplaintsAsync(string callerRole, int? callerFranchiseeId, long? callerStudentId, CancellationToken cancellationToken = default);
    Task<int> CreateComplaintAsync(CreateComplainQueryRequest request, int? callerFranchiseeId, long? callerStudentId, CancellationToken cancellationToken = default);
    Task<bool> DeleteComplaintAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class SupportService : ISupportService
{
    private readonly ISupportRepository _repo;

    public SupportService(ISupportRepository repo)
    {
        _repo = repo;
    }

    public Task<IReadOnlyList<HardwareStatusRecord>> GetHardwareTicketsAsync(CancellationToken cancellationToken = default)
        => _repo.GetHardwareTicketsAsync(cancellationToken);

    public async Task<(int Id, string Hid, decimal DueAmount)> CreateHardwareTicketAsync(CreateHardwareTicketRequest request, CancellationToken cancellationToken = default)
    {
        var due = Math.Max(0m, request.AmountCharged - request.AmountReceived);
        var hid = $"HW-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(100, 999)}";
        var id = await _repo.CreateHardwareTicketAsync(request, due, hid, cancellationToken);
        return (id, hid, due);
    }

    public Task<bool> UpdateHardwareStatusAsync(int id, string productStatus, decimal amountCharged, decimal amountReceived, CancellationToken cancellationToken = default)
        => _repo.UpdateHardwareStatusAsync(id, productStatus, amountReceived, Math.Max(0m, amountCharged - amountReceived), cancellationToken);

    public Task<IReadOnlyList<PlacementEntity>> GetPlacementsAsync(string callerRole, int? callerVillageId, CancellationToken cancellationToken = default)
        => _repo.GetPlacementsAsync(callerRole == AppRoles.Franchisee ? callerVillageId : null, cancellationToken);

    public Task<int> CreatePlacementAsync(CreatePlacementRequest request, CancellationToken cancellationToken = default)
        => _repo.CreatePlacementAsync(request, cancellationToken);

    public Task<bool> DeletePlacementAsync(int id, CancellationToken cancellationToken = default)
        => _repo.DeletePlacementAsync(id, cancellationToken);

    public Task<IReadOnlyList<ComplainQueryEntity>> GetComplaintsAsync(string callerRole, int? callerFranchiseeId, long? callerStudentId, CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate)
            return _repo.GetComplaintsAsync(null, callerStudentId ?? -1, cancellationToken);

        return _repo.GetComplaintsAsync(callerRole == AppRoles.Franchisee ? callerFranchiseeId ?? -1 : null, null, cancellationToken);
    }

    public Task<int> CreateComplaintAsync(CreateComplainQueryRequest request, int? callerFranchiseeId, long? callerStudentId, CancellationToken cancellationToken = default)
        => _repo.CreateComplaintAsync(request, callerFranchiseeId, callerStudentId, cancellationToken);

    public Task<bool> DeleteComplaintAsync(int id, CancellationToken cancellationToken = default)
        => _repo.DeleteComplaintAsync(id, cancellationToken);
}
