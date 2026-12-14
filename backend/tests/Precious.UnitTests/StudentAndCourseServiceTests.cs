using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;
using Xunit;

namespace Precious.UnitTests;

public sealed class StudentAndCourseServiceTests
{
    [Fact]
    public async Task RegisterStudent_FranchiseeCreatesPendingStudentScopedToOwnCenter()
    {
        var studentRepo = new InMemoryStudentRepository();
        var courseRepo = new InMemoryCourseRepository();
        var sut = new StudentService(studentRepo, courseRepo, new PasswordService());

        var created = await sut.RegisterStudentAsync(
            new UpsertStudentRequest
            {
                CandidateName = "Suman Devi",
                FatherName = "Ramesh",
                DateOfBirth = "2002-08-12",
                StudentHomeNo = "9999900099",
                CourseId = 1,
                Fvid = 999 // must be overridden by Franchisee caller's center villageId (5)
            },
            callerRole: AppRoles.Franchisee,
            callerFranchiseeCode: "PC/UP/LKO",
            callerVillageId: 5);

        Assert.False(created.IsVerified);
        Assert.StartsWith("PC/", created.RollNo);
        Assert.StartsWith("CLP-91/", created.SerialNo);
        Assert.Equal(8, created.InitialPassword.Length);

        var stored = await studentRepo.GetStudentByIdAsync(created.StudentId);
        Assert.NotNull(stored);
        Assert.Equal(5, stored!.Fvid);
    }

    [Fact]
    public async Task RegisterStudent_AdminAutoVerifiesStudent()
    {
        var studentRepo = new InMemoryStudentRepository();
        var sut = new StudentService(studentRepo, new InMemoryCourseRepository(), new PasswordService());

        var created = await sut.RegisterStudentAsync(
            new UpsertStudentRequest
            {
                CandidateName = "Vikram",
                FatherName = "Suresh",
                DateOfBirth = "2001-04-02",
                StudentHomeNo = "9999900088",
                CourseId = 1,
                Fvid = 2
            },
            callerRole: AppRoles.Admin,
            callerFranchiseeCode: "PC/HQ/001",
            callerVillageId: 1);

        Assert.True(created.IsVerified);
    }

    [Fact]
    public async Task FranchiseeCannotReadOrModifyOtherCenterStudent()
    {
        var studentRepo = new InMemoryStudentRepository();
        studentRepo.Records.Add(new StudentDetailRecord
        {
            StudentId = 50,
            CandidateName = "Other Center Student",
            Fvid = 22,
            CourseId = 1
        });
        var sut = new StudentService(studentRepo, new InMemoryCourseRepository(), new PasswordService());

        var readOther = await sut.GetStudentByIdAsync(50, AppRoles.Franchisee, callerVillageId: 5, callerStudentId: null);
        Assert.Null(readOther);

        var (found, forbidden) = await sut.UpdateStudentAsync(
            50,
            new UpsertStudentRequest { CandidateName = "Hack", FatherName = "X", DateOfBirth = "2000-01-01", StudentHomeNo = "1", CourseId = 1 },
            AppRoles.Franchisee,
            callerVillageId: 5);

        Assert.True(found);
        Assert.True(forbidden);
    }

    [Fact]
    public async Task StudentRole_CanOnlyReadOwnProfile()
    {
        var studentRepo = new InMemoryStudentRepository();
        studentRepo.Records.Add(new StudentDetailRecord { StudentId = 10, CandidateName = "Student A" });
        studentRepo.Records.Add(new StudentDetailRecord { StudentId = 11, CandidateName = "Student B" });
        var sut = new StudentService(studentRepo, new InMemoryCourseRepository(), new PasswordService());

        Assert.NotNull(await sut.GetStudentByIdAsync(10, AppRoles.Student, null, callerStudentId: 10));
        Assert.Null(await sut.GetStudentByIdAsync(11, AppRoles.Student, null, callerStudentId: 10));
    }

    private sealed class InMemoryCourseRepository : ICourseRepository
    {
        private readonly CourseCatalogItem _adca = new() { CourseId = 1, CourseName = "ADCA", CourseFullName = "ADCA" };
        public Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<CourseCatalogItem>>([_adca]);
        public Task<CourseCatalogItem?> GetCourseByIdAsync(int courseId, CancellationToken cancellationToken = default)
            => Task.FromResult<CourseCatalogItem?>(courseId == 1 ? _adca : null);
        public Task<int> CreateCourseAsync(UpsertCourseRequest request, CancellationToken cancellationToken = default) => Task.FromResult(2);
        public Task<bool> UpdateCourseAsync(int courseId, UpsertCourseRequest request, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<IReadOnlyList<PaperEntity>> GetPapersAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<PaperEntity>>([]);
        public Task<int> CreatePaperAsync(UpsertPaperRequest request, CancellationToken cancellationToken = default) => Task.FromResult(1);
        public Task<bool> UpdatePaperAsync(int pid, UpsertPaperRequest request, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<bool> DeletePaperAsync(int pid, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task<IReadOnlyList<CoursePaperMappingEntity>> GetCoursePapersAsync(int courseId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<CoursePaperMappingEntity>>([]);
        public Task ReplaceCoursePapersAsync(int courseId, IReadOnlyList<int> paperIds, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private sealed class InMemoryStudentRepository : IStudentRepository
    {
        public List<StudentDetailRecord> Records { get; } = [];

        public Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(StudentFilterQuery query, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<StudentSummaryRecord>>(
                Records.Where(r => !query.CenterVillageId.HasValue || r.Fvid == query.CenterVillageId)
                       .Select(r => new StudentSummaryRecord
                       {
                           StudentId = r.StudentId,
                           CandidateName = r.CandidateName,
                           RollNo = r.RollNo,
                           Fvid = r.Fvid,
                           IsShow = r.IsShow
                       }).ToList());

        public Task<StudentDetailRecord?> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Records.FirstOrDefault(r => r.StudentId == studentId));

        public Task<long> GetNextStudentSequenceAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(Records.Count == 0 ? 1L : Records.Max(r => r.StudentId) + 1);

        public Task<long> CreateStudentAsync(
            UpsertStudentRequest request, string courseName, string formNo, string rollNo,
            string serialNo, string passwordHash, bool isShow, CancellationToken cancellationToken = default)
        {
            var id = Records.Count == 0 ? 1L : Records.Max(r => r.StudentId) + 1;
            Records.Add(new StudentDetailRecord
            {
                StudentId = id,
                FormNo = formNo,
                RollNo = rollNo,
                SerialNo = serialNo,
                CandidateName = request.CandidateName,
                Fvid = request.Fvid,
                CourseId = request.CourseId,
                CourseEnrolled = courseName,
                IsShow = isShow
            });
            return Task.FromResult(id);
        }

        public Task<bool> UpdateStudentAsync(long studentId, UpsertStudentRequest request, string courseName, CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        public Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        public Task<bool> DeleteStudentAsync(long studentId, CancellationToken cancellationToken = default)
            => Task.FromResult(true);
    }
}
