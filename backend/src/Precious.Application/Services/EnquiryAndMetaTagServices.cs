using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Application.Services;

public interface IEnquiryService
{
    Task<IReadOnlyList<StudentEnquiryRecord>> GetEnquiriesAsync(string? search, CancellationToken cancellationToken = default);
    Task<int> CreateEnquiryAsync(CreatePublicEnquiryRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateFollowUpsAsync(int sid, UpdateEnquiryFollowUpRequest request, CancellationToken cancellationToken = default);
}

public sealed class EnquiryService : IEnquiryService
{
    private readonly IEnquiryRepository _repository;

    public EnquiryService(IEnquiryRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<StudentEnquiryRecord>> GetEnquiriesAsync(string? search, CancellationToken cancellationToken = default)
        => _repository.GetEnquiriesAsync(search?.Trim(), cancellationToken);

    public Task<int> CreateEnquiryAsync(CreatePublicEnquiryRequest request, CancellationToken cancellationToken = default)
        => _repository.CreateEnquiryAsync(request, cancellationToken);

    public Task<bool> UpdateFollowUpsAsync(int sid, UpdateEnquiryFollowUpRequest request, CancellationToken cancellationToken = default)
        => _repository.UpdateFollowUpsAsync(sid, request, cancellationToken);
}

public interface IMetaTagService
{
    Task<MetaTagRecord?> GetByPageAsync(string page, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MetaTagRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<int> CreateAsync(UpsertMetaTagRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpsertMetaTagRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class MetaTagService : IMetaTagService
{
    private readonly IMetaTagRepository _repository;

    public MetaTagService(IMetaTagRepository repository)
    {
        _repository = repository;
    }

    public Task<MetaTagRecord?> GetByPageAsync(string page, CancellationToken cancellationToken = default)
        => _repository.GetByPageAsync(page.Trim(), cancellationToken);

    public Task<IReadOnlyList<MetaTagRecord>> GetAllAsync(CancellationToken cancellationToken = default)
        => _repository.GetAllAsync(cancellationToken);

    public Task<int> CreateAsync(UpsertMetaTagRequest request, CancellationToken cancellationToken = default)
        => _repository.CreateAsync(request, cancellationToken);

    public Task<bool> UpdateAsync(int id, UpsertMetaTagRequest request, CancellationToken cancellationToken = default)
        => _repository.UpdateAsync(id, request, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _repository.DeleteAsync(id, cancellationToken);
}
