using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Precious.Application.DTOs;
using Precious.Application.Services;
using Precious.Domain.Entities;
using Precious.Domain.Enums;

namespace Precious.Api.Controllers;

[ApiController]
[Route("api/courses")]
[Authorize]
public sealed class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseCatalogItem>>> GetCourses(CancellationToken cancellationToken)
        => Ok(await _courseService.GetCoursesAsync(cancellationToken));

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreateCourse([FromBody] UpsertCourseRequest request, CancellationToken cancellationToken)
    {
        var courseId = await _courseService.CreateCourseAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetCourses), new { courseId }, new { courseId });
    }

    [HttpPut("{courseId:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> UpdateCourse(int courseId, [FromBody] UpsertCourseRequest request, CancellationToken cancellationToken)
        => await _courseService.UpdateCourseAsync(courseId, request, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{courseId:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeleteCourse(int courseId, CancellationToken cancellationToken)
        => await _courseService.DeleteCourseAsync(courseId, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("papers")]
    public async Task<ActionResult<IReadOnlyList<PaperEntity>>> GetPapers(CancellationToken cancellationToken)
        => Ok(await _courseService.GetPapersAsync(cancellationToken));

    [HttpPost("papers")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<ActionResult<object>> CreatePaper([FromBody] UpsertPaperRequest request, CancellationToken cancellationToken)
    {
        var pid = await _courseService.CreatePaperAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetPapers), new { pid }, new { pid });
    }

    [HttpPut("papers/{pid:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> UpdatePaper(int pid, [FromBody] UpsertPaperRequest request, CancellationToken cancellationToken)
        => await _courseService.UpdatePaperAsync(pid, request, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("papers/{pid:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeletePaper(int pid, CancellationToken cancellationToken)
        => await _courseService.DeletePaperAsync(pid, cancellationToken) ? NoContent() : NotFound();

    [HttpGet("{courseId:int}/papers")]
    public async Task<ActionResult<IReadOnlyList<CoursePaperMappingEntity>>> GetCoursePapers(int courseId, CancellationToken cancellationToken)
        => Ok(await _courseService.GetCoursePapersAsync(courseId, cancellationToken));

    [HttpPut("{courseId:int}/papers")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.ClientOperator}")]
    public async Task<IActionResult> ReplaceCoursePapers(int courseId, [FromBody] MapCoursePapersRequest request, CancellationToken cancellationToken)
    {
        await _courseService.ReplaceCoursePapersAsync(courseId, request, cancellationToken);
        return NoContent();
    }
}
