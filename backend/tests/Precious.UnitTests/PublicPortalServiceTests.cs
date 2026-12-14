using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Xunit;

namespace Precious.UnitTests;

public sealed class PublicPortalServiceTests
{
    [Fact]
    public async Task VerifyStudent_ReturnsExpectedVerificationMessage_ForUnverifiedAndVerified()
    {
        var repo = new InMemoryPublicPortalRepository
        {
            Students =
            [
                new StudentVerificationRecord
                {
                    StudentId = 1,
                    RollNo = "PC/UP/001",
                    CandidateName = "Aarav",
                    DateOfBirth = "2003-05-14",
                    IsShow = true,
                    IsAdmit = true
                },
                new StudentVerificationRecord
                {
                    StudentId = 2,
                    RollNo = "PC/UP/002",
                    CandidateName = "Neha",
                    DateOfBirth = "2004-01-10",
                    IsShow = false,
                    IsAdmit = false
                }
            ]
        };

        var sut = new PublicPortalService(repo);

        var verified = await sut.VerifyStudentAsync("PC/UP/001", null, null, null);
        Assert.NotNull(verified);
        Assert.True(verified!.IsVerified);
        Assert.Contains("eligible", verified.StatusMessage, StringComparison.OrdinalIgnoreCase);

        var pending = await sut.VerifyStudentAsync(null, "Neha", "2004-01-10", null);
        Assert.NotNull(pending);
        Assert.False(pending!.IsVerified);
        Assert.Contains("Hard copy", pending.StatusMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LookupResult_RequiresPublishFlagOne()
    {
        var repo = new InMemoryPublicPortalRepository
        {
            Results =
            [
                new PublicResultRecord { ResultId = 1, StudentId = 1, RollNo = "PC/UP/001", Total = 412, PublishFlag = 1 },
                new PublicResultRecord { ResultId = 2, StudentId = 2, RollNo = "PC/UP/002", Total = 350, PublishFlag = 0 }
            ]
        };

        var sut = new PublicPortalService(repo);

        var published = await sut.LookupResultAsync("PC/UP/001");
        Assert.True(published.Found);
        Assert.True(published.IsPublished);
        Assert.Equal(412, published.Result!.Total);

        var unpublished = await sut.LookupResultAsync("PC/UP/002");
        Assert.True(unpublished.Found);
        Assert.False(unpublished.IsPublished);
        Assert.Null(unpublished.Result);
    }

    private sealed class InMemoryPublicPortalRepository : IPublicPortalRepository
    {
        public List<CourseCatalogItem> Courses { get; init; } = [];
        public List<StudentVerificationRecord> Students { get; init; } = [];
        public List<PublicResultRecord> Results { get; init; } = [];
        public List<HardwareStatusRecord> Hardware { get; init; } = [];

        public Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(string? search, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<CourseCatalogItem>>(Courses);

        public Task<StudentVerificationRecord?> FindStudentByRollNoAsync(string rollNo, CancellationToken cancellationToken = default)
            => Task.FromResult(Students.FirstOrDefault(s => string.Equals(s.RollNo, rollNo, StringComparison.OrdinalIgnoreCase)));

        public Task<StudentVerificationRecord?> FindStudentByNameAndDobAsync(string candidateName, string dateOfBirth, CancellationToken cancellationToken = default)
            => Task.FromResult(Students.FirstOrDefault(s =>
                string.Equals(s.CandidateName, candidateName, StringComparison.OrdinalIgnoreCase) &&
                s.DateOfBirth == dateOfBirth));

        public Task<StudentVerificationRecord?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Students.FirstOrDefault(s => s.StudentId == studentId));

        public Task<PublicResultRecord?> FindPublishedResultByRollNoAsync(string rollNo, CancellationToken cancellationToken = default)
            => Task.FromResult(Results.FirstOrDefault(r => string.Equals(r.RollNo, rollNo, StringComparison.OrdinalIgnoreCase)));

        public Task<HardwareStatusRecord?> FindHardwareStatusByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(Hardware.FirstOrDefault(h => h.Id == id));

        public Task<int> CreateFranchiseeApplicationAsync(CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken = default)
            => Task.FromResult(1);
    }
}
