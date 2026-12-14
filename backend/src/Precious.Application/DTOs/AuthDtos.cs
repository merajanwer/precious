using System.ComponentModel.DataAnnotations;
using Precious.Domain.Enums;

namespace Precious.Application.DTOs;

public sealed class LoginRequest
{
    [Required]
    public LoginPortal Portal { get; set; } = LoginPortal.Admin;

    [Required]
    [MaxLength(200)]
    public string Identifier { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Legacy OnlineExam (?id=...) mode: when true, authenticates against StudentCCCPractice email/password.
    /// </summary>
    public bool IsCccPractice { get; set; }
}

public sealed record UserProfileDto(
    string SubjectId,
    string Username,
    string DisplayName,
    string Role,
    int? FranchiseeId,
    string? FranchiseeCode,
    int? VillageId,
    long? StudentId,
    string? RollNo);

public sealed record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    UserProfileDto User);

public sealed class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    [MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "PreciousApi";
    public string Audience { get; set; } = "PreciousFrontend";
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 120;
}
