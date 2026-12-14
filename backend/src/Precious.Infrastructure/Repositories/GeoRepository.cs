using Dapper;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class GeoRepository : IGeoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public GeoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<StateRecord>> GetStatesAsync(string? search, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id AS Id, COALESCE(state, '') AS State
            FROM dbprecious.state
            WHERE (@Search IS NULL OR state ILIKE '%' || @Search || '%')
            ORDER BY state ASC, id ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<StateRecord>(
            new CommandDefinition(sql, new { Search = string.IsNullOrWhiteSpace(search) ? null : search }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateStateAsync(string stateName, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.state (state)
            VALUES (@StateName)
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { StateName = stateName }, cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteStateAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.state WHERE id = @Id;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<CityRecord>> GetCitiesAsync(int? stateId, string? search, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                c.cid AS Cid,
                COALESCE(c.cityname, '') AS CityName,
                COALESCE(c.id, 0) AS StateId,
                COALESCE(s.state, '') AS StateName
            FROM dbprecious.city c
            LEFT JOIN dbprecious.state s ON s.id = c.id
            WHERE (@StateId IS NULL OR c.id = @StateId)
              AND (@Search IS NULL OR c.cityname ILIKE '%' || @Search || '%' OR s.state ILIKE '%' || @Search || '%')
            ORDER BY c.cityname ASC, c.cid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<CityRecord>(
            new CommandDefinition(sql, new { StateId = stateId, Search = string.IsNullOrWhiteSpace(search) ? null : search }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateCityAsync(string cityName, int stateId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.city (cityname, id)
            VALUES (@CityName, @StateId)
            RETURNING cid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { CityName = cityName, StateId = stateId }, cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteCityAsync(int cid, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.city WHERE cid = @Cid;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Cid = cid }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<IReadOnlyList<VillageRecord>> GetVillagesAsync(int? cityId, string? search, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                v.vid AS Vid,
                COALESCE(v.villagename, '') AS VillageName,
                COALESCE(v.cid, 0) AS CityId,
                COALESCE(c.cityname, '') AS CityName,
                COALESCE(c.id, 0) AS StateId,
                COALESCE(s.state, '') AS StateName
            FROM dbprecious.village v
            LEFT JOIN dbprecious.city c ON c.cid = v.cid
            LEFT JOIN dbprecious.state s ON s.id = c.id
            WHERE (@CityId IS NULL OR v.cid = @CityId)
              AND (@Search IS NULL OR v.villagename ILIKE '%' || @Search || '%' OR c.cityname ILIKE '%' || @Search || '%')
            ORDER BY v.villagename ASC, v.vid ASC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<VillageRecord>(
            new CommandDefinition(sql, new { CityId = cityId, Search = string.IsNullOrWhiteSpace(search) ? null : search }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateVillageAsync(string villageName, int cityId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.village (villagename, cid)
            VALUES (@VillageName, @CityId)
            RETURNING vid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { VillageName = villageName, CityId = cityId }, cancellationToken: cancellationToken));
    }

    public async Task<bool> DeleteVillageAsync(int vid, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.village WHERE vid = @Vid;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Vid = vid }, cancellationToken: cancellationToken)) > 0;
    }
}
