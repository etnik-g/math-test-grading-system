using MathTestGrading.Application.Abstractions;
using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using Microsoft.AspNetCore.Mvc;

namespace MathTestGrading.Web.Controllers;

[ApiController]
[Route("api/exams")]
public sealed class ExamsController(IExamXmlParser xmlParser, IExamGradingService gradingService) : ControllerBase
{
    /// <summary>Uploads a teacher's exam export XML file and grades every task it contains.</summary>
    [HttpPost("upload")]
    [ProducesResponseType<ExamUploadResultDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExamUploadResultDto>> Upload(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0)
        {
            return Problem("The uploaded file is empty.", statusCode: StatusCodes.Status400BadRequest);
        }

        ParsedExamUploadDto parsed;
        try
        {
            await using var stream = file.OpenReadStream();
            parsed = xmlParser.Parse(stream);
        }
        catch (XmlParsingException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        var result = await gradingService.ProcessUploadAsync(parsed, ct);
        return Ok(result);
    }

    /// <summary>Gets the per-task breakdown of a single graded exam attempt.</summary>
    [HttpGet("{examId:int}")]
    [ProducesResponseType<ExamDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExamDetailDto>> GetExam(int examId, CancellationToken ct)
    {
        var detail = await gradingService.GetExamDetailAsync(examId, ct);
        return detail is null ? NotFound() : Ok(detail);
    }
}
