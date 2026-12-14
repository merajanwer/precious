using System.Security.Cryptography;
using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Application.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(CancellationToken cancellationToken = default);
    Task<int> CreateCourseAsync(UpsertCourseRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateCourseAsync(int courseId, UpsertCourseRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaperEntity>> GetPapersAsync(CancellationToken cancellationToken = default);
    Task<int> CreatePaperAsync(UpsertPaperRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdatePaperAsync(int pid, UpsertPaperRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeletePaperAsync(int pid, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CoursePaperMappingEntity>> GetCoursePapersAsync(int courseId, CancellationToken cancellationToken = default);
    Task ReplaceCoursePapersAsync(int courseId, MapCoursePapersRequest request, CancellationToken cancellationToken = default);
}

public sealed class CourseService : ICourseService
{
    private readonly ICourseRepository _repository;

    public CourseService(ICourseRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CourseCatalogItem>> GetCoursesAsync(CancellationToken cancellationToken = default)
        => _repository.GetCoursesAsync(cancellationToken);

    public Task<int> CreateCourseAsync(UpsertCourseRequest request, CancellationToken cancellationToken = default)
        => _repository.CreateCourseAsync(request, cancellationToken);

    public Task<bool> UpdateCourseAsync(int courseId, UpsertCourseRequest request, CancellationToken cancellationToken = default)
        => _repository.UpdateCourseAsync(courseId, request, cancellationToken);

    public Task<bool> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default)
        => _repository.DeleteCourseAsync(courseId, cancellationToken);

    public Task<IReadOnlyList<PaperEntity>> GetPapersAsync(CancellationToken cancellationToken = default)
        => _repository.GetPapersAsync(cancellationToken);

    public Task<int> CreatePaperAsync(UpsertPaperRequest request, CancellationToken cancellationToken = default)
        => _repository.CreatePaperAsync(request, cancellationToken);

    public Task<bool> UpdatePaperAsync(int pid, UpsertPaperRequest request, CancellationToken cancellationToken = default)
        => _repository.UpdatePaperAsync(pid, request, cancellationToken);

    public Task<bool> DeletePaperAsync(int pid, CancellationToken cancellationToken = default)
        => _repository.DeletePaperAsync(pid, cancellationToken);

    public Task<IReadOnlyList<CoursePaperMappingEntity>> GetCoursePapersAsync(int courseId, CancellationToken cancellationToken = default)
        => _repository.GetCoursePapersAsync(courseId, cancellationToken);

    public Task ReplaceCoursePapersAsync(int courseId, MapCoursePapersRequest request, CancellationToken cancellationToken = default)
        => _repository.ReplaceCoursePapersAsync(courseId, request.PaperIds.Distinct().ToList(), cancellationToken);
}

public interface IStudentService
{
    Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(
        StudentFilterQuery query,
        string callerRole,
        int? callerVillageId,
        CancellationToken cancellationToken = default);

    Task<StudentDetailRecord?> GetStudentByIdAsync(
        long studentId,
        string callerRole,
        int? callerVillageId,
        long? callerStudentId,
        CancellationToken cancellationToken = default);

    Task<CreateStudentResponse> RegisterStudentAsync(
        UpsertStudentRequest request,
        string callerRole,
        string? callerFranchiseeCode,
        int? callerVillageId,
        CancellationToken cancellationToken = default);

    Task<(bool Found, bool Forbidden)> UpdateStudentAsync(
        long studentId,
        UpsertStudentRequest request,
        string callerRole,
        int? callerVillageId,
        CancellationToken cancellationToken = default);

    Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default);

    Task<(bool Found, bool Forbidden)> DeleteStudentAsync(
        long studentId,
        string callerRole,
        int? callerVillageId,
        CancellationToken cancellationToken = default);
}

public sealed class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IPasswordService _passwordService;

    public StudentService(
        IStudentRepository studentRepository,
        ICourseRepository courseRepository,
        IPasswordService passwordService)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
        _passwordService = passwordService;
    }

    public Task<IReadOnlyList<StudentSummaryRecord>> GetStudentsAsync(
        StudentFilterQuery query,
        string callerRole,
        int? callerVillageId,
        CancellationToken cancellationToken = default)
    {
        var effectiveQuery = new StudentFilterQuery
        {
            Search = query.Search?.Trim(),
            CourseId = query.CourseId,
            IsVerified = query.IsVerified,
            CenterVillageId = callerRole == AppRoles.Franchisee ? callerVillageId ?? -1 : query.CenterVillageId
        };

        return _studentRepository.GetStudentsAsync(effectiveQuery, cancellationToken);
    }

    public async Task<StudentDetailRecord?> GetStudentByIdAsync(
        long studentId,
        string callerRole,
        int? callerVillageId,
        long? callerStudentId,
        CancellationToken cancellationToken = default)
    {
        if (callerRole is AppRoles.Student or AppRoles.ExamCandidate && callerStudentId != studentId)
            return null;

        var record = await _studentRepository.GetStudentByIdAsync(studentId, cancellationToken);
        if (record is null)
            return null;

        if (callerRole == AppRoles.Franchisee && record.Fvid != callerVillageId)
            return null;

        return record;
    }

    public async Task<CreateStudentResponse> RegisterStudentAsync(
        UpsertStudentRequest request,
        string callerRole,
        string? callerFranchiseeCode,
        int? callerVillageId,
        CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetCourseByIdAsync(request.CourseId, cancellationToken)
            ?? throw new ArgumentException("Selected course does not exist.");

        if (callerRole == AppRoles.Franchisee && callerVillageId.HasValue)
        {
            request.Fvid = callerVillageId.Value;
        }

        var nextSeq = await _studentRepository.GetNextStudentSequenceAsync(cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var codePrefix = !string.IsNullOrWhiteSpace(callerFranchiseeCode) && callerFranchiseeCode.Length >= 3
            ? callerFranchiseeCode[..3].ToUpperInvariant()
            : "PCC";

        var formNo = nextSeq.ToString();
        var rollNo = string.IsNullOrWhiteSpace(request.CustomRollNo)
            ? $"{codePrefix}{now:MMyyyy}{nextSeq}"
            : request.CustomRollNo.Trim().ToUpperInvariant();
        var serialNo = $"CLP-91/{now:MMyy}{nextSeq}";

        var initialPassword = GenerateInitialPassword(8);
        var passwordHash = _passwordService.HashPassword(initialPassword);

        // Preserved from Admin/StudentRegistration.aspx.cs: Admin registers as verified; Franchisee stays pending HO verification
        var isShow = callerRole is AppRoles.Admin or AppRoles.ClientOperator;

        var studentId = await _studentRepository.CreateStudentAsync(
            request,
            course.CourseName,
            formNo,
            rollNo,
            serialNo,
            passwordHash,
            isShow,
            cancellationToken);

        return new CreateStudentResponse(studentId, formNo, rollNo, serialNo, initialPassword, isShow);
    }

    public async Task<(bool Found, bool Forbidden)> UpdateStudentAsync(
        long studentId,
        UpsertStudentRequest request,
        string callerRole,
        int? callerVillageId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _studentRepository.GetStudentByIdAsync(studentId, cancellationToken);
        if (existing is null)
            return (false, false);

        if (callerRole == AppRoles.Franchisee && existing.Fvid != callerVillageId)
            return (true, true);

        var course = await _courseRepository.GetCourseByIdAsync(request.CourseId, cancellationToken)
            ?? throw new ArgumentException("Selected course does not exist.");

        if (callerRole == AppRoles.Franchisee)
            request.Fvid = existing.Fvid;

        await _studentRepository.UpdateStudentAsync(studentId, request, course.CourseName, cancellationToken);
        return (true, false);
    }

    public Task<bool> SetVerificationStatusAsync(long studentId, bool isShow, CancellationToken cancellationToken = default)
        => _studentRepository.SetVerificationStatusAsync(studentId, isShow, cancellationToken);

    public async Task<(bool Found, bool Forbidden)> DeleteStudentAsync(
        long studentId,
        string callerRole,
        int? callerVillageId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _studentRepository.GetStudentByIdAsync(studentId, cancellationToken);
        if (existing is null)
            return (false, false);

        if (callerRole == AppRoles.Franchisee && existing.Fvid != callerVillageId)
            return (true, true);

        await _studentRepository.DeleteStudentAsync(studentId, cancellationToken);
        return (true, false);
    }

    private static string GenerateInitialPassword(int length)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var result = new char[length];
        for (var i = 0; i < length; i++)
        {
            result[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
        }
        return new string(result);
    }
}
