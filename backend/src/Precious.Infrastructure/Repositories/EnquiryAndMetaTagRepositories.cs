using Dapper;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Infrastructure.Repositories;

public sealed class EnquiryRepository : IEnquiryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EnquiryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<StudentEnquiryRecord>> GetEnquiriesAsync(string? search, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                sid AS Sid,
                COALESCE(candidatename, '') AS CandidateName,
                COALESCE(dateenquire, '') AS DateEnquire,
                COALESCE(fulladdress, '') AS FullAddress,
                COALESCE(contact, '') AS Contact,
                COALESCE(qualification, '') AS Qualification,
                COALESCE(parentoccupa, '') AS ParentOccupa,
                COALESCE(course, '') AS Course,
                COALESCE(media, '') AS Media,
                COALESCE(remark, '') AS Remark,
                follow1 AS Follow1,
                date1 AS Date1,
                follow2 AS Follow2,
                date2 AS Date2,
                follow3 AS Follow3,
                date3 AS Date3
            FROM dbprecious.stuenquire
            WHERE (@Search IS NULL
                OR candidatename ILIKE '%' || @Search || '%'
                OR contact ILIKE '%' || @Search || '%'
                OR course ILIKE '%' || @Search || '%')
            ORDER BY sid DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<StudentEnquiryRecord>(
            new CommandDefinition(sql, new { Search = string.IsNullOrWhiteSpace(search) ? null : search }, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateEnquiryAsync(CreatePublicEnquiryRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.stuenquire (
                candidatename, dateenquire, fulladdress, contact,
                qualification, parentoccupa, course, media, remark
            )
            VALUES (
                @CandidateName, TO_CHAR(NOW(), 'YYYY-MM-DD'), @FullAddress, @Contact,
                @Qualification, @ParentOccupation, @Course, @Media, @Remark
            )
            RETURNING sid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateFollowUpsAsync(int sid, UpdateEnquiryFollowUpRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.stuenquire
            SET follow1 = @Follow1,
                date1 = @Date1,
                follow2 = @Follow2,
                date2 = @Date2,
                follow3 = @Follow3,
                date3 = @Date3
            WHERE sid = @Sid;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var affected = await conn.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                Sid = sid,
                request.Follow1,
                request.Date1,
                request.Follow2,
                request.Date2,
                request.Follow3,
                request.Date3
            },
            cancellationToken: cancellationToken));
        return affected > 0;
    }
}

public sealed class MetaTagRepository : IMetaTagRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public MetaTagRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<MetaTagRecord?> GetByPageAsync(string page, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(page, '') AS Page,
                COALESCE(title, '') AS Title,
                COALESCE(descriptions, '') AS Descriptions,
                COALESCE(keywords, '') AS Keywords,
                COALESCE(author, '') AS Author,
                COALESCE(copyright, '') AS Copyright,
                COALESCE(robots, '') AS Robots,
                COALESCE(google_site_verification, '') AS GoogleSiteVerification,
                COALESCE(msvalidate, '') AS MsValidate
            FROM dbprecious.metatags
            WHERE LOWER(page) = LOWER(@Page)
            LIMIT 1;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<MetaTagRecord>(
            new CommandDefinition(sql, new { Page = page }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<MetaTagRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                id AS Id,
                COALESCE(page, '') AS Page,
                COALESCE(title, '') AS Title,
                COALESCE(descriptions, '') AS Descriptions,
                COALESCE(keywords, '') AS Keywords,
                COALESCE(author, '') AS Author,
                COALESCE(copyright, '') AS Copyright,
                COALESCE(robots, '') AS Robots,
                COALESCE(google_site_verification, '') AS GoogleSiteVerification,
                COALESCE(msvalidate, '') AS MsValidate
            FROM dbprecious.metatags
            ORDER BY id DESC;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = await conn.QueryAsync<MetaTagRecord>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<int> CreateAsync(UpsertMetaTagRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbprecious.metatags (
                page, title, descriptions, keywords, author, copyright, robots, google_site_verification, msvalidate
            )
            VALUES (
                @Page, @Title, @Descriptions, @Keywords, @Author, @Copyright, @Robots, @GoogleSiteVerification, @MsValidate
            )
            RETURNING id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateAsync(int id, UpsertMetaTagRequest request, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbprecious.metatags
            SET page = @Page,
                title = @Title,
                descriptions = @Descriptions,
                keywords = @Keywords,
                author = @Author,
                copyright = @Copyright,
                robots = @Robots,
                google_site_verification = @GoogleSiteVerification,
                msvalidate = @MsValidate
            WHERE id = @Id;
            """;

        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        var affected = await conn.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                Id = id,
                request.Page,
                request.Title,
                request.Descriptions,
                request.Keywords,
                request.Author,
                request.Copyright,
                request.Robots,
                request.GoogleSiteVerification,
                request.MsValidate
            },
            cancellationToken: cancellationToken));
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbprecious.metatags WHERE id = @Id;";
        using var conn = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        return await conn.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)) > 0;
    }
}
