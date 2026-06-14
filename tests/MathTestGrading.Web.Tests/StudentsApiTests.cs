using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MathTestGrading.Application.Dtos;

namespace MathTestGrading.Web.Tests;

public sealed class StudentsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;

    public StudentsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetExams_UnknownStudent_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/students/no-such-student/exams");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetExams_SeededStudentWithNoUploads_ReturnsEmptyHistory()
    {
        var summary = await _client.GetFromJsonAsync<StudentExamSummaryDto>("/api/students/00001/exams", JsonOptions);

        Assert.NotNull(summary);
        Assert.Equal("00001", summary!.StudentId);
        Assert.Empty(summary.Exams);
    }
}
