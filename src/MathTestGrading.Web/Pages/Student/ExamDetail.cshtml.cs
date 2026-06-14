using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MathTestGrading.Web.Pages.Student;

public class ExamDetailModel(IExamGradingService gradingService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int ExamId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StudentId { get; set; }

    public ExamDetailDto? Detail { get; private set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        Detail = await gradingService.GetExamDetailAsync(ExamId, ct);
    }
}
