using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using Microsoft.AspNetCore.Mvc;

namespace MathTestGrading.Web.Controllers;

[ApiController]
[Route("api/teachers")]
public sealed class TeachersController(IExamGradingService gradingService) : ControllerBase
{
    /// <summary>Gets a teacher's students and how many exams each has submitted.</summary>
    [HttpGet("{teacherId}/students")]
    [ProducesResponseType<TeacherStudentsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TeacherStudentsDto>> GetStudents(string teacherId, CancellationToken ct)
    {
        var result = await gradingService.GetTeacherStudentsAsync(teacherId, ct);
        return result is null ? NotFound() : Ok(result);
    }
}
