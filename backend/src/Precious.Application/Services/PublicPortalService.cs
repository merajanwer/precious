using Precious.Application.DTOs;
using Precious.Application.Interfaces;
using Precious.Domain.Entities;

namespace Precious.Application.Services;

public interface IPublicPortalService
{
    Task<IReadOnlyList<CourseCatalogDto>> GetCoursesAsync(string? search, CancellationToken cancellationToken = default);
    Task<StudentVerificationDto?> VerifyStudentAsync(string? rollNo, string? candidateName, string? dateOfBirth, long? studentId, CancellationToken cancellationToken = default);
    Task<(bool Found, bool IsPublished, string? Message, PublicResultDto? Result)> LookupResultAsync(string rollNo, CancellationToken cancellationToken = default);
    Task<HardwareStatusDto?> LookupHardwareStatusAsync(int id, CancellationToken cancellationToken = default);
    Task<int> SubmitFranchiseeApplicationAsync(CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken = default);
}

public sealed class PublicPortalService : IPublicPortalService
{
    private readonly IPublicPortalRepository _repository;

    public PublicPortalService(IPublicPortalRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CourseCatalogDto>> GetCoursesAsync(string? search, CancellationToken cancellationToken = default)
    {
        var courses = await _repository.GetCoursesAsync(search?.Trim(), cancellationToken);
        return courses.Select(c => new CourseCatalogDto(
            c.CourseId,
            c.CourseName,
            c.CourseFullName,
            c.Price,
            c.Semester,
            c.NoOfMonths)).ToList();
    }

    public async Task<StudentVerificationDto?> VerifyStudentAsync(
        string? rollNo,
        string? candidateName,
        string? dateOfBirth,
        long? studentId,
        CancellationToken cancellationToken = default)
    {
        StudentVerificationRecord? rec = null;
        if (!string.IsNullOrWhiteSpace(rollNo))
        {
            rec = await _repository.FindStudentByRollNoAsync(rollNo.Trim(), cancellationToken);
        }
        else if (studentId.HasValue && studentId.Value > 0)
        {
            rec = await _repository.FindStudentByIdAsync(studentId.Value, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(candidateName) && !string.IsNullOrWhiteSpace(dateOfBirth))
        {
            rec = await _repository.FindStudentByNameAndDobAsync(candidateName.Trim(), dateOfBirth.Trim(), cancellationToken);
        }

        if (rec is null)
        {
            return null;
        }

        // Legacy rule preserved from CheckStatus.aspx.cs
        var statusMessage = rec.IsShow
            ? "Registration verified. Application is active and eligible for online fee/admit processing."
            : "Hard copy has not been verified/received yet by Head Office.";

        return new StudentVerificationDto(
            rec.StudentId,
            rec.FormNo,
            rec.RollNo,
            rec.CandidateName,
            rec.FatherName,
            rec.DateOfBirth,
            rec.CourseName,
            rec.PeriodFromTo,
            rec.IsShow,
            rec.IsAdmit,
            rec.IsProjectShow,
            statusMessage);
    }

    public async Task<(bool Found, bool IsPublished, string? Message, PublicResultDto? Result)> LookupResultAsync(
        string rollNo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rollNo))
        {
            return (false, false, "Roll number is required.", null);
        }

        var rec = await _repository.FindPublishedResultByRollNoAsync(rollNo.Trim(), cancellationToken);
        if (rec is null)
        {
            return (false, false, "Roll number does not exist.", null);
        }

        // Legacy rule preserved from result.aspx.cs: m2 == 1 indicates published result
        if (rec.PublishFlag != 1)
        {
            return (true, false, "Result is not published yet. Please contact your Center Manager.", null);
        }

        return (true, true, null, new PublicResultDto(
            rec.ResultId,
            rec.StudentId,
            rec.RollNo,
            rec.CandidateName,
            rec.FatherName,
            rec.CourseName,
            rec.PeriodFromTo,
            rec.Total,
            rec.Percentage,
            rec.Divisions,
            rec.IsProjectShow));
    }

    public async Task<HardwareStatusDto?> LookupHardwareStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return null;
        var rec = await _repository.FindHardwareStatusByIdAsync(id, cancellationToken);
        return rec is null
            ? null
            : new HardwareStatusDto(
                rec.Id,
                rec.Date,
                rec.Hid,
                rec.CustomerName,
                rec.ProductItemName,
                rec.Problem,
                rec.AmountCharged,
                rec.AmountReceived,
                rec.DueAmount,
                rec.ProductStatus,
                rec.WarrantyStatus,
                rec.DeliveryDate,
                rec.Remark);
    }

    public Task<int> SubmitFranchiseeApplicationAsync(CreateFranchiseeApplicationRequest request, CancellationToken cancellationToken = default)
        => _repository.CreateFranchiseeApplicationAsync(request, cancellationToken);
}
