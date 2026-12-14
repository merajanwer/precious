using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Enums;

namespace Precious.Application.Services;

public sealed record AuthResult(bool Succeeded, string? ErrorMessage, bool IsLockedOut, LoginResponse? Response);

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<bool> ChangePasswordAsync(string subjectId, string role, ChangePasswordRequest request, CancellationToken cancellationToken = default);
}

public sealed class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IAuthRepository authRepository,
        IPasswordService passwordService,
        IJwtTokenService jwtTokenService)
    {
        _authRepository = authRepository;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var identifier = request.Identifier.Trim();
        var password = request.Password.Trim();

        return request.Portal switch
        {
            LoginPortal.Admin => await AuthenticateFranchAsync(identifier, password, isAdminPortal: true, cancellationToken),
            LoginPortal.Franchisee => await AuthenticateFranchAsync(identifier, password, isAdminPortal: false, cancellationToken),
            LoginPortal.Student => await AuthenticateStudentAsync(identifier, password, allowDobFallback: true, role: AppRoles.Student, cancellationToken),
            LoginPortal.OnlineExam => request.IsCccPractice
                ? await AuthenticateCccCandidateAsync(identifier, password, cancellationToken)
                : await AuthenticateStudentAsync(identifier, password, allowDobFallback: false, role: AppRoles.ExamCandidate, cancellationToken),
            _ => new AuthResult(false, "Unsupported login portal.", false, null)
        };
    }

    public async Task<bool> ChangePasswordAsync(string subjectId, string role, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (role is AppRoles.Admin or AppRoles.ClientOperator or AppRoles.Franchisee)
        {
            if (!TryParsePrefixedId(subjectId, "franch:", out var id))
                return false;

            var account = await _authRepository.FindFranchByIdAsync(id, cancellationToken);
            if (account is null || !_passwordService.VerifyPassword(request.CurrentPassword, account.PasswordHash, account.LegacyPassword, out _))
                return false;

            await _authRepository.UpdateFranchPasswordHashAsync(id, _passwordService.HashPassword(request.NewPassword), cancellationToken);
            return true;
        }

        if (role is AppRoles.Student or AppRoles.ExamCandidate)
        {
            if (!TryParsePrefixedLong(subjectId, "student:", out var studentId))
                return false;

            var student = await _authRepository.FindStudentByIdAsync(studentId, cancellationToken);
            if (student is null || !_passwordService.VerifyPassword(request.CurrentPassword, student.PasswordHash, student.LegacyDeliveryPassword, out _))
                return false;

            await _authRepository.UpdateStudentPasswordHashAsync(studentId, _passwordService.HashPassword(request.NewPassword), cancellationToken);
            return true;
        }

        return false;
    }

    private async Task<AuthResult> AuthenticateFranchAsync(string username, string password, bool isAdminPortal, CancellationToken cancellationToken)
    {
        var account = await _authRepository.FindFranchByUsernameAsync(username, cancellationToken);
        if (account is null)
            return new AuthResult(false, "Invalid username or password.", false, null);

        var isAdminRole = account.Role is AppRoles.Admin or AppRoles.ClientOperator;
        if (isAdminPortal && !isAdminRole)
            return new AuthResult(false, "Invalid username or password.", false, null);

        if (!account.IsActive)
            return new AuthResult(false, "Account is deactivated. Please contact the administrator.", true, null);

        if (!_passwordService.VerifyPassword(password, account.PasswordHash, account.LegacyPassword, out var needsRehash))
            return new AuthResult(false, "Invalid username or password.", false, null);

        if (needsRehash)
            await _authRepository.UpdateFranchPasswordHashAsync(account.Id, _passwordService.HashPassword(password), cancellationToken);

        var profile = new UserProfileDto(
            SubjectId: $"franch:{account.Id}",
            Username: account.Username,
            DisplayName: string.IsNullOrWhiteSpace(account.FranchiseName) ? account.InstituteName : account.FranchiseName,
            Role: string.IsNullOrWhiteSpace(account.Role) ? AppRoles.Franchisee : account.Role,
            FranchiseeId: account.Id,
            FranchiseeCode: account.FranchiseeCode,
            VillageId: account.Vid,
            StudentId: null,
            RollNo: null);

        var (token, expiresAtUtc) = _jwtTokenService.CreateToken(profile);
        return new AuthResult(true, null, false, new LoginResponse(token, expiresAtUtc, profile));
    }

    private async Task<AuthResult> AuthenticateStudentAsync(string identifier, string password, bool allowDobFallback, string role, CancellationToken cancellationToken)
    {
        var student = await _authRepository.FindStudentForLoginAsync(identifier, cancellationToken);
        if (student is null || !student.IsShow)
            return new AuthResult(false, "Invalid student credentials or account not activated.", false, null);

        var valid = _passwordService.VerifyPassword(password, student.PasswordHash, student.LegacyDeliveryPassword, out var needsRehash);
        if (!valid && allowDobFallback && string.IsNullOrWhiteSpace(student.PasswordHash))
        {
            valid = _passwordService.VerifyPassword(password, null, student.DateOfBirth, out needsRehash);
        }

        if (!valid)
            return new AuthResult(false, "Invalid student credentials.", false, null);

        if (needsRehash)
            await _authRepository.UpdateStudentPasswordHashAsync(student.StudentId, _passwordService.HashPassword(password), cancellationToken);

        var profile = new UserProfileDto(
            SubjectId: $"student:{student.StudentId}",
            Username: string.IsNullOrWhiteSpace(student.RollNo) ? student.CandidateName : student.RollNo,
            DisplayName: student.CandidateName,
            Role: role,
            FranchiseeId: null,
            FranchiseeCode: null,
            VillageId: student.Fvid,
            StudentId: student.StudentId,
            RollNo: student.RollNo);

        var (token, expiresAtUtc) = _jwtTokenService.CreateToken(profile);
        return new AuthResult(true, null, false, new LoginResponse(token, expiresAtUtc, profile));
    }

    private async Task<AuthResult> AuthenticateCccCandidateAsync(string email, string password, CancellationToken cancellationToken)
    {
        var candidate = await _authRepository.FindCccCandidateByEmailAsync(email, cancellationToken);
        if (candidate is null || !candidate.IsActive)
            return new AuthResult(false, "Invalid candidate credentials.", false, null);

        if (!_passwordService.VerifyPassword(password, candidate.PasswordHash, candidate.LegacyPassword, out var needsRehash))
            return new AuthResult(false, "Invalid candidate credentials.", false, null);

        if (needsRehash)
            await _authRepository.UpdateCccCandidatePasswordHashAsync(candidate.Id, _passwordService.HashPassword(password), cancellationToken);

        var profile = new UserProfileDto(
            SubjectId: $"ccc:{candidate.Id}",
            Username: candidate.Email,
            DisplayName: candidate.StudentName,
            Role: AppRoles.ExamCandidate,
            FranchiseeId: null,
            FranchiseeCode: null,
            VillageId: null,
            StudentId: candidate.Id,
            RollNo: null);

        var (token, expiresAtUtc) = _jwtTokenService.CreateToken(profile);
        return new AuthResult(true, null, false, new LoginResponse(token, expiresAtUtc, profile));
    }

    private static bool TryParsePrefixedId(string subjectId, string prefix, out int id)
    {
        id = 0;
        return subjectId.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(subjectId[prefix.Length..], out id);
    }

    private static bool TryParsePrefixedLong(string subjectId, string prefix, out long id)
    {
        id = 0;
        return subjectId.StartsWith(prefix, StringComparison.Ordinal) && long.TryParse(subjectId[prefix.Length..], out id);
    }
}
