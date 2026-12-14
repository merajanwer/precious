using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/stock")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
public sealed class StockController : ControllerBase
{
    private readonly IStockService _service;

    public StockController(IStockService service)
    {
        _service = service;
    }

    private (string Role, int? Fid) Claims()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? fid = int.TryParse(User.FindFirstValue("franchisee_id"), out var f) ? f : null;
        return (role, fid);
    }

    [HttpGet("books")]
    public async Task<ActionResult<IReadOnlyList<StockBookEntity>>> GetBooks(CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        return Ok(await _service.GetBooksAsync(role, fid, cancellationToken));
    }

    [HttpPost("books")]
    public async Task<ActionResult<object>> CreateBook([FromBody] CreateStockBookRequest request, CancellationToken cancellationToken)
    {
        var (_, fid) = Claims();
        var id = await _service.CreateBookAsync(request, fid, cancellationToken);
        return CreatedAtAction(nameof(GetBooks), new { id }, new { id });
    }

    [HttpGet("receives")]
    public async Task<ActionResult<IReadOnlyList<StockReceiveEntity>>> GetReceives(CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        return Ok(await _service.GetReceivesAsync(role, fid, cancellationToken));
    }

    [HttpPost("receive")]
    public async Task<ActionResult<object>> ReceiveStock([FromBody] StockReceiveRequest request, CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        var (ok, err, id) = await _service.ReceiveStockAsync(request, role, fid, cancellationToken);
        return ok ? Ok(new { id }) : BadRequest(new { message = err });
    }

    [HttpGet("issues")]
    public async Task<ActionResult<IReadOnlyList<StockIssueEntity>>> GetIssues(CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        return Ok(await _service.GetIssuesAsync(role, fid, cancellationToken));
    }

    [HttpPost("issue")]
    public async Task<ActionResult<object>> IssueStock([FromBody] StockIssueRequest request, CancellationToken cancellationToken)
    {
        var (role, fid) = Claims();
        var (ok, err, id) = await _service.IssueStockAsync(request, role, fid, cancellationToken);
        return ok ? Ok(new { id }) : BadRequest(new { message = err });
    }
}

[ApiController]
[Route("api/employees")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator},{AppRoles.Franchisee}")]
public sealed class EmployeesController : ControllerBase
{
    private readonly IHrPayrollService _service;

    public EmployeesController(IHrPayrollService service)
    {
        _service = service;
    }

    private (string Role, int? Vid) Claims()
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? vid = int.TryParse(User.FindFirstValue("village_id"), out var v) ? v : null;
        return (role, vid);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeEntity>>> GetEmployees(CancellationToken cancellationToken)
    {
        var (role, vid) = Claims();
        return Ok(await _service.GetEmployeesAsync(role, vid, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateEmployee([FromBody] UpsertEmployeeRequest request, CancellationToken cancellationToken)
    {
        var (_, vid) = Claims();
        var id = await _service.CreateEmployeeAsync(request, vid, cancellationToken);
        return CreatedAtAction(nameof(GetEmployees), new { id }, new { id });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateEmployee(long id, [FromBody] UpsertEmployeeRequest request, CancellationToken cancellationToken)
        => await _service.UpdateEmployeeAsync(id, request, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("salaries")]
    public async Task<ActionResult<IReadOnlyList<EmployeeSalaryEntity>>> GetSalaries(CancellationToken cancellationToken)
    {
        var (role, vid) = Claims();
        return Ok(await _service.GetSalariesAsync(role, vid, cancellationToken));
    }

    [HttpPost("salaries")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> PaySalary([FromBody] PayEmployeeSalaryRequest request, CancellationToken cancellationToken)
    {
        var (salaryId, grossPay) = await _service.PaySalaryAsync(request, cancellationToken);
        return Ok(new { salaryId, grossPay });
    }
}
