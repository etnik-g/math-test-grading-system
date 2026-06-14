using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MathTestGrading.Web.Pages.Student;

public class AnalyticsModel(IExamGradingService gradingService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? StudentId { get; set; }

    public StudentExamSummaryDto? Summary { get; private set; }

    public bool StudentNotFound { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(StudentId))
        {
            return;
        }

        Summary = await gradingService.GetStudentExamsAsync(StudentId.Trim(), ct);
        StudentNotFound = Summary is null;
    }
}
