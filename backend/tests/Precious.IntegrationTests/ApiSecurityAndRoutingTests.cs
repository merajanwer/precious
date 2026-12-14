using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;
using Xunit;

namespace Precious.IntegrationTests;

public sealed class ApiSecurityAndRoutingTests : IClassFixture<ApiSecurityAndRoutingTests.TestWebAppFactory>
{
    private readonly HttpClient _client;

    public ApiSecurityAndRoutingTests(TestWebAppFactory factory)
    {
        _client = factory.HttpClient;
    }

    [Fact]
    public async Task HealthLive_ReturnsOkAnonymously()
    {
        var resp = await _client.GetAsync("/api/health/live");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Theory]
    [InlineData("GET", "/api/students")]
    [InlineData("GET", "/api/fees/receipts")]
    [InlineData("GET", "/api/stock/books")]
    [InlineData("GET", "/api/employees")]
    [InlineData("GET", "/api/enquiries")]
    [InlineData("GET", "/api/auth/me")]
    public async Task ProtectedEndpoints_RejectUnauthenticatedWith401(string method, string path)
    {
        var req = new HttpRequestMessage(new HttpMethod(method), path);
        var resp = await _client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task PublicPortalEndpoints_WorkWithoutAuthentication()
    {
        var coursesResp = await _client.GetAsync("/api/public/courses");
        Assert.Equal(HttpStatusCode.OK, coursesResp.StatusCode);

        var verifyResp = await _client.GetAsync("/api/public/verify-student?rollNo=PC/UP/001");
        Assert.Equal(HttpStatusCode.OK, verifyResp.StatusCode);
    }

    [Fact]
    public async Task LoginAndRoleIsolation_EnforcesAdminVsFranchiseeVsStudentPolicies()
    {
        var franchLogin = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            portal = LoginPortal.Franchisee,
            identifier = "lko_center",
            password = "Password@123"
        });
        Assert.Equal(HttpStatusCode.OK, franchLogin.StatusCode);
        var franchPayload = await franchLogin.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(franchPayload);

        var rechargeReq = new HttpRequestMessage(HttpMethod.Post, "/api/wallet/recharge")
        {
            Content = JsonContent.Create(new { franchiseeId = 2, amount = 500, remark = "Self Credit Attempt" })
        };
        rechargeReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", franchPayload!.AccessToken);
        var rechargeResp = await _client.SendAsync(rechargeReq);
        Assert.Equal(HttpStatusCode.Forbidden, rechargeResp.StatusCode);

        var studentLogin = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            portal = LoginPortal.Student,
            identifier = "PC/UP/001",
            password = "Password@123"
        });
        Assert.Equal(HttpStatusCode.OK, studentLogin.StatusCode);
        var studentPayload = await studentLogin.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(studentPayload);

        var meReq = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentPayload!.AccessToken);
        var meResp = await _client.SendAsync(meReq);
        Assert.Equal(HttpStatusCode.OK, meResp.StatusCode);

        var dirReq = new HttpRequestMessage(HttpMethod.Get, "/api/students");
        dirReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentPayload.AccessToken);
        var dirResp = await _client.SendAsync(dirReq);
        Assert.Equal(HttpStatusCode.Forbidden, dirResp.StatusCode);
    }

    public sealed class TestWebAppFactory : WebApplicationFactory<Program>
    {
        private IHost? _kestrelHost;
        public HttpClient HttpClient { get; }

        static TestWebAppFactory()
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Host=127.0.0.1;Port=5432;Database=precious_test;Username=postgres;Password=postgres");
            Environment.SetEnvironmentVariable("Jwt__Issuer", "PreciousApi");
            Environment.SetEnvironmentVariable("Jwt__Audience", "PreciousFrontend");
            Environment.SetEnvironmentVariable("Jwt__SigningKey", "IntegrationTest_SigningKey_AtLeast32Bytes!");
            Environment.SetEnvironmentVariable("Jwt__AccessTokenMinutes", "60");
        }

        public TestWebAppFactory()
        {
            // Trigger CreateHost via base, then expose real Kestrel client
            _ = Services;
            var server = _kestrelHost!.Services.GetRequiredService<IServer>();
            var addresses = server.Features.Get<IServerAddressesFeature>()!.Addresses;
            HttpClient = new HttpClient { BaseAddress = new Uri(addresses.First()) };
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseKestrel();
            builder.UseUrls("http://127.0.0.1:0");
            builder.ConfigureAppConfiguration((_, cfg) =>
            {
                cfg.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Host=127.0.0.1;Port=5432;Database=precious_test;Username=postgres;Password=postgres",
                    ["Jwt:Issuer"] = "PreciousApi",
                    ["Jwt:Audience"] = "PreciousFrontend",
                    ["Jwt:SigningKey"] = "IntegrationTest_SigningKey_AtLeast32Bytes!",
                    ["Jwt:AccessTokenMinutes"] = "60"
                });
            });

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAuthRepository>();
                services.RemoveAll<IPublicPortalRepository>();
                services.AddSingleton<IAuthRepository, FakeAuthRepository>();
                services.AddSingleton<IPublicPortalRepository, FakePublicPortalRepository>();
            });
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Build real Kestrel host instead of TestServer so .NET 8 Mvc.Testing works cleanly even under .NET 10+ RollForward
            var testHost = builder.Build();
            builder.ConfigureWebHost(webHostBuilder => webHostBuilder.UseKestrel());
            _kestrelHost = builder.Build();
            _kestrelHost.Start();
            return testHost;
        }

        protected override void Dispose(bool disposing)
        {
            HttpClient.Dispose();
            _kestrelHost?.Dispose();
            base.Dispose(disposing);
        }
    }

    private sealed class FakeAuthRepository : IAuthRepository
    {
        private readonly string _hash = new PasswordService().HashPassword("Password@123");

        public Task<FranchAccount?> FindFranchByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            if (username == "lko_center")
            {
                return Task.FromResult<FranchAccount?>(new FranchAccount
                {
                    Id = 2,
                    FranchiseeCode = "PC/UP/LKO",
                    FranchiseName = "Lucknow Center",
                    Username = "lko_center",
                    PasswordHash = _hash,
                    Role = AppRoles.Franchisee,
                    IsActive = true,
                    Vid = 5
                });
            }
            return Task.FromResult<FranchAccount?>(null);
        }

        public Task<FranchAccount?> FindFranchByIdAsync(int id, CancellationToken cancellationToken = default) => Task.FromResult<FranchAccount?>(null);
        public Task UpdateFranchPasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<StudentAccount?> FindStudentForLoginAsync(string identifier, CancellationToken cancellationToken = default)
        {
            if (identifier == "PC/UP/001")
            {
                return Task.FromResult<StudentAccount?>(new StudentAccount
                {
                    StudentId = 10,
                    CandidateName = "Aarav Verma",
                    RollNo = "PC/UP/001",
                    PasswordHash = _hash,
                    IsShow = true,
                    Fvid = 5
                });
            }
            return Task.FromResult<StudentAccount?>(null);
        }

        public Task<StudentAccount?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default) => Task.FromResult<StudentAccount?>(null);
        public Task UpdateStudentPasswordHashAsync(long studentId, string passwordHash, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<CccPracticeCandidate?> FindCccCandidateByEmailAsync(string email, CancellationToken cancellationToken = default) => Task.FromResult<CccPracticeCandidate?>(null);
        public Task UpdateCccCandidatePasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FakePublicPortalRepository : IPublicPortalRepository
    {
        public Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(string? search, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<CourseCatalogItem>>([new() { CourseId = 1, CourseName = "ADCA", CourseFullName = "ADCA", Price = 12000 }]);

        public Task<StudentVerificationRecord?> FindStudentByRollNoAsync(string rollNo, CancellationToken cancellationToken = default)
            => Task.FromResult<StudentVerificationRecord?>(rollNo == "PC/UP/001"
                ? new StudentVerificationRecord { StudentId = 10, RollNo = "PC/UP/001", CandidateName = "Aarav Verma", CourseName = "ADCA", IsShow = true, IsAdmit = true }
                : null);

        public Task<StudentVerificationRecord?> FindStudentByNameAndDobAsync(string candidateName, string dateOfBirth, CancellationToken cancellationToken = default)
            => Task.FromResult<StudentVerificationRecord?>(null);
        public Task<StudentVerificationRecord?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult<StudentVerificationRecord?>(null);
        public Task<PublicResultRecord?> FindPublishedResultByRollNoAsync(string rollNo, CancellationToken cancellationToken = default)
            => Task.FromResult<PublicResultRecord?>(null);
        public Task<HardwareStatusRecord?> FindHardwareStatusByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult<HardwareStatusRecord?>(null);
        public Task<int> CreateFranchiseeApplicationAsync(CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken = default)
            => Task.FromResult(1);
    }
}
