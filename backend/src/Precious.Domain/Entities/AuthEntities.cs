namespace Precious.Domain.Entities;

public sealed class FranchAccount
{
    public int Id { get; set; }
    public string FranchiseeCode { get; set; } = string.Empty;
    public string FranchiseName { get; set; } = string.Empty;
    public string InstituteName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? LegacyPassword { get; set; }
    public string? PasswordHash { get; set; }
    public string Role { get; set; } = "Franchisee";
    public bool IsActive { get; set; }
    public int? Sid { get; set; }
    public int? Cid { get; set; }
    public int? Vid { get; set; }
}

public sealed class StudentAccount
{
    public long StudentId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string? LegacyDeliveryPassword { get; set; }
    public string? PasswordHash { get; set; }
    public bool IsShow { get; set; }
    public bool IsAdmit { get; set; }
    public int? Fvid { get; set; }
    public int? CourseId { get; set; }
    public string? CourseEnrolled { get; set; }
}

public sealed class CccPracticeCandidate
{
    public int Id { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? LegacyPassword { get; set; }
    public string? PasswordHash { get; set; }
    public bool IsActive { get; set; }
}
