using Precious.Application.DTOs;
using Precious.Domain.Entities;

namespace Precious.Application.Interfaces;

public interface IPublicPortalRepository
{
    Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(string? search, CancellationToken cancellationToken = default);
    Task<StudentVerificationRecord?> FindStudentByRollNoAsync(string rollNo, CancellationToken cancellationToken = default);
    Task<StudentVerificationRecord?> FindStudentByNameAndDobAsync(string candidateName, string dateOfBirth, CancellationToken cancellationToken = default);
    Task<StudentVerificationRecord?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default);
    Task<PublicResultRecord?> FindPublishedResultByRollNoAsync(string rollNo, CancellationToken cancellationToken = default);
    Task<HardwareStatusRecord?> FindHardwareStatusByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateFranchiseeApplicationAsync(CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken = default);
}

public interface IEnquiryRepository
{
    Task<IReadOnlyList<StudentEnquiryRecord>> GetEnquiriesAsync(string? search, CancellationToken cancellationToken = default);
    Task<int> CreateEnquiryAsync(CreatePublicEnquiryRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateFollowUpsAsync(int sid, UpdateEnquiryFollowUpRequest request, CancellationToken cancellationToken = default);
}

public interface IMetaTagRepository
{
    Task<MetaTagRecord?> GetByPageAsync(string page, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MetaTagRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<int> CreateAsync(UpsertMetaTagRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpsertMetaTagRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
