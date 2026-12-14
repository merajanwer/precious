using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Precious.Application.DTOs;

namespace Precious.Application.Services;

public interface IJwtTokenService
{
    (string Token, DateTimeOffset ExpiresAtUtc) CreateToken(UserProfileDto user);
}

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public (string Token, DateTimeOffset ExpiresAtUtc) CreateToken(UserProfileDto user)
    {
        if (string.IsNullOrWhiteSpace(_settings.SigningKey) || Encoding.UTF8.GetByteCount(_settings.SigningKey) < 32)
        {
            throw new InvalidOperationException("Jwt:SigningKey must be configured with at least 32 bytes.");
        }

        var now = DateTimeOffset.UtcNow;
        var expires = now.AddMinutes(_settings.AccessTokenMinutes > 0 ? _settings.AccessTokenMinutes : 120);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.SubjectId),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(ClaimTypes.NameIdentifier, user.SubjectId),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Role, user.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        if (user.FranchiseeId.HasValue)
            claims.Add(new("franchisee_id", user.FranchiseeId.Value.ToString()));
        if (!string.IsNullOrWhiteSpace(user.FranchiseeCode))
            claims.Add(new("franchisee_code", user.FranchiseeCode));
        if (user.VillageId.HasValue)
            claims.Add(new("village_id", user.VillageId.Value.ToString()));
        if (user.StudentId.HasValue)
            claims.Add(new("student_id", user.StudentId.Value.ToString()));
        if (!string.IsNullOrWhiteSpace(user.RollNo))
            claims.Add(new("roll_no", user.RollNo));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expires.UtcDateTime,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
