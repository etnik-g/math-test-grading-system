using System.Text;
using MathTestGrading.Application.Abstractions;
using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MathTestGrading.Web.Pages.Teacher;

public class UploadModel(IExamXmlParser xmlParser, IExamGradingService gradingService) : PageModel
{
    [BindProperty]
    public IFormFile? ExamFile { get; set; }

    [BindProperty]
    public string? ExamXml { get; set; }

    public ExamUploadResultDto? Result { get; private set; }

    public string? ErrorMessage { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        Stream xmlStream;
        if (ExamFile is { Length: > 0 })
        {
            xmlStream = ExamFile.OpenReadStream();
        }
        else if (!string.IsNullOrWhiteSpace(ExamXml))
        {
            xmlStream = new MemoryStream(Encoding.UTF8.GetBytes(ExamXml));
        }
        else
        {
            ErrorMessage = "Please choose an XML file or paste XML content below.";
            return Page();
        }

        ParsedExamUploadDto parsed;
        try
        {
            await using (xmlStream)
            {
                parsed = xmlParser.Parse(xmlStream);
            }
        }
        catch (XmlParsingException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }

        Result = await gradingService.ProcessUploadAsync(parsed, ct);
        return Page();
    }
}
