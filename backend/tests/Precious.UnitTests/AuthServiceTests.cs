using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;
using Xunit;

namespace Precious.UnitTests;

public sealed class AuthServiceTests
{
    private static JwtTokenService CreateJwtService() => new(Options.Create(new JwtSettings
    {
        Issuer = "PreciousApi",
        Audience = "PreciousFrontend",
        SigningKey = "TestOnly_SigningKey_WithMoreThan32BytesLength!",
        AccessTokenMinutes = 60
    }));

    [Fact]
    public async Task AdminLogin_WithBCryptHash_ReturnsJwtWithAdminClaims()
    {
        var passwordService = new PasswordService();
        var repo = new InMemoryAuthRepository
        {
            FranchAccounts =
            [
                new FranchAccount
                {
                    Id = 1,
                    FranchiseeCode = "PC/HQ/001",
                    FranchiseName = "Head Office Admin",
                    Username = "admin",
                    PasswordHash = passwordService.HashPassword("Precious@123"),
                    Role = AppRoles.Admin,
                    IsActive = true,
                    Vid = 3
                }
            ]
        };

        var sut = new AuthService(repo, passwordService, CreateJwtService());
        var result = await sut.LoginAsync(new LoginRequest
        {
            Portal = LoginPortal.Admin,
            Identifier = "admin",
            Password = "Precious@123"
        });

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Response);
        Assert.Equal(AppRoles.Admin, result.Response!.User.Role);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Response.AccessToken);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == AppRoles.Admin);
    }

    [Fact]
    public async Task FranchiseeLogin_WithLegacyPlaintext_RehashesAndClearsPlaintext()
    {
        var passwordService = new PasswordService();
        var franch = new FranchAccount
        {
            Id = 7,
            FranchiseeCode = "PC/UP/LKO-01",
            FranchiseName = "Lucknow Center",
            Username = "lko_center",
            LegacyPassword = "legacy_pass_99",
            PasswordHash = null,
            Role = AppRoles.Franchisee,
            IsActive = true,
            Vid = 12
        };
        var repo = new InMemoryAuthRepository { FranchAccounts = [franch] };
        var sut = new AuthService(repo, passwordService, CreateJwtService());

        var result = await sut.LoginAsync(new LoginRequest
        {
            Portal = LoginPortal.Franchisee,
            Identifier = "lko_center",
            Password = "legacy_pass_99"
        });

        Assert.True(result.Succeeded);
        Assert.NotNull(franch.PasswordHash);
        Assert.Null(franch.LegacyPassword);
        Assert.True(BCrypt.Net.BCrypt.Verify("legacy_pass_99", franch.PasswordHash));
    }

    [Fact]
    public async Task FranchiseeLogin_CannotUseAdminPortal()
    {
        var passwordService = new PasswordService();
        var repo = new InMemoryAuthRepository
        {
            FranchAccounts =
            [
                new FranchAccount
                {
                    Id = 9,
                    Username = "center_user",
                    PasswordHash = passwordService.HashPassword("Pass@123"),
                    Role = AppRoles.Franchisee,
                    IsActive = true
                }
            ]
        };

        var sut = new AuthService(repo, passwordService, CreateJwtService());
        var result = await sut.LoginAsync(new LoginRequest
        {
            Portal = LoginPortal.Admin,
            Identifier = "center_user",
            Password = "Pass@123"
        });

        Assert.False(result.Succeeded);
        Assert.Null(result.Response);
    }

    [Fact]
    public async Task InactiveFranchisee_IsRejectedAsLockedOut()
    {
        var passwordService = new PasswordService();
        var repo = new InMemoryAuthRepository
        {
            FranchAccounts =
            [
                new FranchAccount
                {
                    Id = 10,
                    Username = "locked_center",
                    PasswordHash = passwordService.HashPassword("Pass@123"),
                    Role = AppRoles.Franchisee,
                    IsActive = false
                }
            ]
        };

        var sut = new AuthService(repo, passwordService, CreateJwtService());
        var result = await sut.LoginAsync(new LoginRequest
        {
            Portal = LoginPortal.Franchisee,
            Identifier = "locked_center",
            Password = "Pass@123"
        });

        Assert.False(result.Succeeded);
        Assert.True(result.IsLockedOut);
    }

    [Fact]
    public async Task StudentLogin_SupportsDobFallbackWhenUnmigrated_AndRehashes()
    {
        var passwordService = new PasswordService();
        var student = new StudentAccount
        {
            StudentId = 101,
            CandidateName = "Aarav Verma",
            RollNo = "PC/UP/LKO/2026/001",
            DateOfBirth = "2003-05-14",
            IsShow = true
        };
        var repo = new InMemoryAuthRepository { Students = [student] };
        var sut = new AuthService(repo, passwordService, CreateJwtService());

        var result = await sut.LoginAsync(new LoginRequest
        {
            Portal = LoginPortal.Student,
            Identifier = "PC/UP/LKO/2026/001",
            Password = "2003-05-14"
        });

        Assert.True(result.Succeeded);
        Assert.Equal(AppRoles.Student, result.Response!.User.Role);
        Assert.NotNull(student.PasswordHash);
    }

    private sealed class InMemoryAuthRepository : IAuthRepository
    {
        public List<FranchAccount> FranchAccounts { get; init; } = [];
        public List<StudentAccount> Students { get; init; } = [];
        public List<CccPracticeCandidate> CccCandidates { get; init; } = [];

        public Task<FranchAccount?> FindFranchByUsernameAsync(string username, CancellationToken cancellationToken = default)
            => Task.FromResult(FranchAccounts.FirstOrDefault(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase)));

        public Task<FranchAccount?> FindFranchByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(FranchAccounts.FirstOrDefault(x => x.Id == id));

        public Task UpdateFranchPasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default)
        {
            var item = FranchAccounts.First(x => x.Id == id);
            item.PasswordHash = passwordHash;
            item.LegacyPassword = null;
            return Task.CompletedTask;
        }

        public Task<StudentAccount?> FindStudentForLoginAsync(string identifier, CancellationToken cancellationToken = default)
            => Task.FromResult(Students.FirstOrDefault(x =>
                string.Equals(x.RollNo, identifier, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.CandidateName, identifier, StringComparison.OrdinalIgnoreCase)));

        public Task<StudentAccount?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Students.FirstOrDefault(x => x.StudentId == studentId));

        public Task UpdateStudentPasswordHashAsync(long studentId, string passwordHash, CancellationToken cancellationToken = default)
        {
            var item = Students.First(x => x.StudentId == studentId);
            item.PasswordHash = passwordHash;
            item.LegacyDeliveryPassword = null;
            return Task.CompletedTask;
        }

        public Task<CccPracticeCandidate?> FindCccCandidateByEmailAsync(string email, CancellationToken cancellationToken = default)
            => Task.FromResult(CccCandidates.FirstOrDefault(x => string.Equals(x.Email, email, StringComparison.OrdinalIgnoreCase)));

        public Task UpdateCccCandidatePasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default)
        {
            var item = CccCandidates.First(x => x.Id == id);
            item.PasswordHash = passwordHash;
            item.LegacyPassword = null;
            return Task.CompletedTask;
        }
    }
}
