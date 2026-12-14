using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;
using Xunit;

namespace Precious.UnitTests;

public sealed class Phase6OperationsServiceTests
{
    [Fact]
    public async Task StockIssue_PreventsNegativeBalance_AndIsolatesFranchiseeBooks()
    {
        var repo = new InMemoryStockRepository();
        var sut = new StockService(repo);

        var insufficient = await sut.IssueStockAsync(
            new StockIssueRequest { BookId = 1, IssuedQty = 20, RemarkIfAny = "Test" },
            AppRoles.Franchisee,
            callerFranchiseeId: 3);

        Assert.False(insufficient.Succeeded);
        Assert.Contains("Insufficient", insufficient.Error!);

        var wrongCenter = await sut.IssueStockAsync(
            new StockIssueRequest { BookId = 1, IssuedQty = 2 },
            AppRoles.Franchisee,
            callerFranchiseeId: 99);

        Assert.False(wrongCenter.Succeeded);

        var ok = await sut.IssueStockAsync(
            new StockIssueRequest { BookId = 1, IssuedQty = 4 },
            AppRoles.Franchisee,
            callerFranchiseeId: 3);

        Assert.True(ok.Succeeded);
        Assert.Equal(6, repo.BookBalance);
    }

    [Fact]
    public void ComputeGrossPay_ComputesEarningsMinusDeductionsAndFloorsAtZero()
    {
        var gross = HrPayrollService.ComputeGrossPay(new PayEmployeeSalaryRequest
        {
            EmployeeId = 1,
            BasicSalary = 18000,
            Hra = 2000,
            BonusPay = 1000,
            PfDeduction = 1500,
            Tax = 500
        });
        Assert.Equal(19000, gross);

        var floored = HrPayrollService.ComputeGrossPay(new PayEmployeeSalaryRequest
        {
            EmployeeId = 1,
            BasicSalary = 1000,
            AbsCut = 5000
        });
        Assert.Equal(0, floored);
    }

    [Fact]
    public async Task CreateLwes_GeneratesFormattedEarnPcCode()
    {
        var crmRepo = new StubCrmRepo();
        var sut = new CrmService(crmRepo);

        var (_, code) = await sut.CreateLwesAsync(new CreateLwesRequest
        {
            NameOfCandidate = "Deepak",
            MobileNumber = "9999900080"
        });

        Assert.Equal("EarnPC007", code);
    }

    private sealed class InMemoryStockRepository : IStockRepository
    {
        public long BookBalance { get; set; } = 10;
        public Task<IReadOnlyList<StockBookEntity>> GetBooksAsync(int? fid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<StockBookEntity>>([]);
        public Task<StockBookEntity?> GetBookByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<StockBookEntity?>(id == 1 ? new StockBookEntity { Id = 1, Fid = 3, Balance = BookBalance } : null);
        public Task<int> CreateBookAsync(CreateStockBookRequest request, int? fid, CancellationToken cancellationToken = default) => Task.FromResult(2);
        public Task<IReadOnlyList<StockReceiveEntity>> GetReceivesAsync(int? fid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<StockReceiveEntity>>([]);
        public Task<IReadOnlyList<StockIssueEntity>> GetIssuesAsync(int? fid, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<StockIssueEntity>>([]);
        public Task<long> ReceiveStockAsync(StockReceiveRequest request, int? fid, CancellationToken cancellationToken = default)
        {
            BookBalance += request.ReceivedQty;
            return Task.FromResult(1L);
        }
        public Task<int> IssueStockAsync(StockIssueRequest request, int? fid, CancellationToken cancellationToken = default)
        {
            BookBalance -= request.IssuedQty;
            return Task.FromResult(1);
        }
    }

    private sealed class StubCrmRepo : ICrmRepository
    {
        public Task<IReadOnlyList<TelecallingEntity>> GetTelecallingAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<TelecallingEntity>>([]);
        public Task<int> CreateTelecallingAsync(UpsertTelecallingRequest request, CancellationToken cancellationToken = default) => Task.FromResult(1);
        public Task<bool> UpdateTelecallingAsync(int id, UpsertTelecallingRequest request, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<IReadOnlyList<SeminarEntity>> GetSeminarsAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<SeminarEntity>>([]);
        public Task<long> CreateSeminarAsync(CreateSeminarRequest request, CancellationToken cancellationToken = default) => Task.FromResult(1L);
        public Task<IReadOnlyList<LearnWithEarnEntity>> GetLwesAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<LearnWithEarnEntity>>([]);
        public Task<int> GetNextLwesSequenceAsync(CancellationToken cancellationToken = default) => Task.FromResult(7);
        public Task<int> CreateLwesAsync(CreateLwesRequest request, string employeeCode, CancellationToken cancellationToken = default) => Task.FromResult(7);
    }
}
