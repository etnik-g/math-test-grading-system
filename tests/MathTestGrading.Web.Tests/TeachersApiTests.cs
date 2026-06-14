using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MathTestGrading.Application.Dtos;

namespace MathTestGrading.Web.Tests;

public sealed class TeachersApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;

    public TeachersApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetStudents_UnknownTeacher_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/teachers/no-such-teacher/students");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetStudents_SeededTeacher_ReturnsRoster()
    {
        var roster = await _client.GetFromJsonAsync<TeacherStudentsDto>("/api/teachers/11111/students", JsonOptions);

        Assert.NotNull(roster);
        Assert.Equal("11111", roster!.TeacherId);
        Assert.Contains(roster.Students, s => s.StudentId == "00001");
        Assert.Contains(roster.Students, s => s.StudentId == "00002");
        Assert.Contains(roster.Students, s => s.StudentId == "00003");
    }
}
