using Precious.Application.DTOs;
using Precious.Domain.Entities;

namespace Precious.Application.Interfaces;

public interface IStockRepository
{
    Task<IReadOnlyList<StockBookEntity>> GetBooksAsync(int? fid, CancellationToken cancellationToken = default);
    Task<StockBookEntity?> GetBookByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateBookAsync(CreateStockBookRequest request, int? fid, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockReceiveEntity>> GetReceivesAsync(int? fid, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StockIssueEntity>> GetIssuesAsync(int? fid, CancellationToken cancellationToken = default);
    Task<long> ReceiveStockAsync(StockReceiveRequest request, int? fid, CancellationToken cancellationToken = default);
    Task<int> IssueStockAsync(StockIssueRequest request, int? fid, CancellationToken cancellationToken = default);
}

public interface IHrPayrollRepository
{
    Task<IReadOnlyList<EmployeeEntity>> GetEmployeesAsync(int? centerVillageId, CancellationToken cancellationToken = default);
    Task<long> CreateEmployeeAsync(UpsertEmployeeRequest request, int? vid, CancellationToken cancellationToken = default);
    Task<bool> UpdateEmployeeAsync(long id, UpsertEmployeeRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmployeeSalaryEntity>> GetSalariesAsync(int? centerVillageId, CancellationToken cancellationToken = default);
    Task<int> PaySalaryAsync(PayEmployeeSalaryRequest request, long grossPay, CancellationToken cancellationToken = default);
}

public interface ICrmRepository
{
    Task<IReadOnlyList<TelecallingEntity>> GetTelecallingAsync(CancellationToken cancellationToken = default);
    Task<int> CreateTelecallingAsync(UpsertTelecallingRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateTelecallingAsync(int id, UpsertTelecallingRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SeminarEntity>> GetSeminarsAsync(CancellationToken cancellationToken = default);
    Task<long> CreateSeminarAsync(CreateSeminarRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LearnWithEarnEntity>> GetLwesAsync(CancellationToken cancellationToken = default);
    Task<int> GetNextLwesSequenceAsync(CancellationToken cancellationToken = default);
    Task<int> CreateLwesAsync(CreateLwesRequest request, string employeeCode, CancellationToken cancellationToken = default);
}

public interface ISupportRepository
{
    Task<IReadOnlyList<HardwareStatusRecord>> GetHardwareTicketsAsync(CancellationToken cancellationToken = default);
    Task<int> CreateHardwareTicketAsync(CreateHardwareTicketRequest request, decimal dueAmount, string hid, CancellationToken cancellationToken = default);
    Task<bool> UpdateHardwareStatusAsync(int id, string productStatus, decimal amountReceived, decimal dueAmount, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlacementEntity>> GetPlacementsAsync(int? centerVillageId, CancellationToken cancellationToken = default);
    Task<int> CreatePlacementAsync(CreatePlacementRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletePlacementAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ComplainQueryEntity>> GetComplaintsAsync(int? franchiseeId, long? studentId, CancellationToken cancellationToken = default);
    Task<int> CreateComplaintAsync(CreateComplainQueryRequest request, int? franchiseeId, long? studentId, CancellationToken cancellationToken = default);
    Task<bool> DeleteComplaintAsync(int id, CancellationToken cancellationToken = default);
}
