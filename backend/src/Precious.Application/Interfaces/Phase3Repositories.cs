using Precious.Application.DTOs;
using Precious.Domain.Entities;

namespace Precious.Application.Interfaces;

public interface ICourseRepository
{
    Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<CourseCatalogItem?> GetCourseByIdAsync(int courseId, CancellationToken cancellationToken = default);
    Task<int> CreateCourseAsync(UpsertCourseRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateCourseAsync(int courseId, UpsertCourseRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaperEntity>> GetPapersAsync(CancellationToken cancellationToken = default);
    Task<int> CreatePaperAsync(UpsertPaperRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdatePaperAsync(int pid, UpsertPaperRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletePaperAsync(int pid, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CoursePaperMappingEntity>> GetCoursePapersAsync(int courseId, CancellationToken cancellationToken = default);
    Task ReplaceCoursePapersAsync(int courseId, IReadOnlyList<int> paperIds, CancellationToken cancellationToken = default);
}

public interface IStudentRepository
{
    Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(StudentFilterQuery query, CancellationToken cancellationToken = default);
    Task<StudentDetailRecord?> GetStudentByIdAsync(long studentId, CancellationToken cancellationToken = default);
    Task<long> GetNextStudentSequenceAsync(CancellationToken cancellationToken = default);
    Task<long> CreateStudentAsync(
        UpsertStudentRequest request,
        string courseName,
        string formNo,
        string rollNo,
        string serialNo,
        string passwordHash,
        bool isShow,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateStudentAsync(long studentId, UpsertStudentRequest request, string courseName, CancellationToken cancellationToken = default);
    Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default);
    Task<bool> DeleteStudentAsync(long studentId, CancellationToken cancellationToken = default);
}
