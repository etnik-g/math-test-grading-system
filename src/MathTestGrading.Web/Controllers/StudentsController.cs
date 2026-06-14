using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using Microsoft.AspNetCore.Mvc;

namespace MathTestGrading.Web.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(IExamGradingService gradingService) : ControllerBase
{
    /// <summary>Gets a student's exam history, most recent first.</summary>
    [HttpGet("{studentId}/exams")]
    [ProducesResponseType<StudentExamSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentExamSummaryDto>> GetExams(string studentId, CancellationToken ct)
    {
        var summary = await gradingService.GetStudentExamsAsync(studentId, ct);
        return summary is null ? NotFound() : Ok(summary);
    }
}
