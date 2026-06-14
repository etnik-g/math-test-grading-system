using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using MathTestGrading.Application.Dtos;

namespace MathTestGrading.Web.Tests;

public sealed class ExamsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;

    public ExamsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Upload_MassExamFile_GradesAllStudentsAndReturnsSummary()
    {
        using var content = BuildXmlUpload("mass-exam-upload.xml");

        var response = await _client.PostAsync("/api/exams/upload", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<ExamUploadResultDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.Equal("11111", result!.TeacherId);
        Assert.Equal(3, result.StudentsProcessed);
        Assert.Equal(3, result.ExamsCreated);
        Assert.Equal(15, result.TotalTasks);
        Assert.Equal(8, result.CorrectCount);
        Assert.Equal(7, result.IncorrectCount);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public async Task Upload_EmptyFile_ReturnsBadRequest()
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([]);
        fileContent.Headers.ContentType = new("text/xml");
        content.Add(fileContent, "file", "empty.xml");

        var response = await _client.PostAsync("/api/exams/upload", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Upload_NotWellFormedXml_ReturnsBadRequest()
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes("this is not xml"));
        fileContent.Headers.ContentType = new("text/xml");
        content.Add(fileContent, "file", "garbage.xml");

        var response = await _client.PostAsync("/api/exams/upload", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetExam_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/exams/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FullFlow_UploadThenQueryStudentExamsAndExamDetail_ReturnsConsistentGrading()
    {
        using var uploadContent = BuildXmlUpload("single-student-exam.xml");
        var uploadResponse = await _client.PostAsync("/api/exams/upload", uploadContent);
        Assert.Equal(HttpStatusCode.OK, uploadResponse.StatusCode);

        var summary = await _client.GetFromJsonAsync<StudentExamSummaryDto>("/api/students/00001/exams", JsonOptions);
        Assert.NotNull(summary);
        var examSummary = Assert.Single(summary!.Exams, e => e.ExamNumber == 2);

        var detail = await _client.GetFromJsonAsync<ExamDetailDto>($"/api/exams/{examSummary.ExamId}", JsonOptions);
        Assert.NotNull(detail);
        Assert.Equal("00001", detail!.StudentId);
        Assert.Equal(5, detail.Tasks.Count);

        var correctTask = Assert.Single(detail.Tasks, t => t.Expression == "(2+3)*4");
        Assert.True(correctTask.IsCorrect);
        Assert.Equal(20m, correctTask.CorrectAnswer);

        var incorrectTask = Assert.Single(detail.Tasks, t => t.Expression == "10/4");
        Assert.False(incorrectTask.IsCorrect);
        Assert.Equal(2.5m, incorrectTask.CorrectAnswer);
    }

    private static MultipartFormDataContent BuildXmlUpload(string sampleFileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Samples", sampleFileName);
        var bytes = File.ReadAllBytes(path);

        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new("text/xml");
        content.Add(fileContent, "file", sampleFileName);
        return content;
    }
}
