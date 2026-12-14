using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.Interfaces;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/health")]
[AllowAnonymous]
public sealed class HealthController : ControllerBase
{
    private readonly IDbConnectionFactory _connectionFactory;

    public HealthController(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet("live")]
    public IActionResult Live() => Ok(new { status = "live", utc = DateTimeOffset.UtcNow });

    [HttpGet("ready")]
    public async Task<IActionResult> Ready(CancellationToken cancellationToken)
    {
        try
        {
            using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
            var ok = await conn.ExecuteScalarAsync<int>(new CommandDefinition("SELECT 1;", cancellationToken: cancellationToken));
            return ok == 1
                ? Ok(new { status = "ready", database = "connected", utc = DateTimeOffset.UtcNow })
                : StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "degraded" });
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { status = "unavailable", database = "disconnected" });
        }
    }
}
