using System.Data;
using Precious.Domain.Entities;

namespace Precious.Application.Interfaces;

public interface IDbConnectionFactory
{
    Task<IDbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}

public interface IAuthRepository
{
    Task<FranchAccount?> FindFranchByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<FranchAccount?> FindFranchByIdAsync(int id, CancellationToken cancellationToken = default);
    Task UpdateFranchPasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default);

    Task<StudentAccount?> FindStudentForLoginAsync(string identifier, CancellationToken cancellationToken = default);
    Task<StudentAccount?> FindStudentByIdAsync(long studentId, CancellationToken cancellationToken = default);
    Task UpdateStudentPasswordHashAsync(long studentId, string passwordHash, CancellationToken cancellationToken = default);

    Task<CccPracticeCandidate?> FindCccCandidateByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task UpdateCccCandidatePasswordHashAsync(int id, string passwordHash, CancellationToken cancellationToken = default);
}

public interface IGeoRepository
{
    Task<IReadOnlyList<StateRecord>> GetStatesAsync(string? search, CancellationToken cancellationToken = default);
    Task<int> CreateStateAsync(string stateName, CancellationToken cancellationToken = default);
    Task<bool> DeleteStateAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CityRecord>> GetCitiesAsync(int? stateId, string? search, CancellationToken cancellationToken = default);
    Task<int> CreateCityAsync(string cityName, int stateId, CancellationToken cancellationToken = default);
    Task<bool> DeleteCityAsync(int cid, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VillageRecord>> GetVillagesAsync(int? cityId, string? search, CancellationToken cancellationToken = default);
    Task<int> CreateVillageAsync(string villageName, int cityId, CancellationToken cancellationToken = default);
    Task<bool> DeleteVillageAsync(int vid, CancellationToken cancellationToken = default);
}
