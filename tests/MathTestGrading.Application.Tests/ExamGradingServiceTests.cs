using MathTestGrading.Application.Dtos;
using MathTestGrading.Infrastructure.Grading;
using MathTestGrading.Infrastructure.Persistence;
using MathTestGrading.MathProcessor;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MathTestGrading.Application.Tests;

public sealed class ExamGradingServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly MathTestGradingDbContext _db;
    private readonly ExamGradingService _service;

    public ExamGradingServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<MathTestGradingDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new MathTestGradingDbContext(options);
        _db.Database.EnsureCreated();

        _service = new ExamGradingService(_db, new ExpressionEvaluator());
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task ProcessUploadAsync_GradesEachStudentsTasksCorrectly()
    {
        var upload = new ParsedExamUploadDto(
            new ParsedTeacherDto("11111",
            [
                new ParsedStudentDto("12345",
                [
                    new ParsedExamDto(1,
                    [
                        new ParsedTaskDto(1, "2+3/6-4", -1.5m),
                        new ParsedTaskDto(2, "6*2+3-4", 11m),
                    ])
                ]),
                new ParsedStudentDto("54321",
                [
                    new ParsedExamDto(1,
                    [
                        new ParsedTaskDto(1, "2+3/6-4", 74m),
                        new ParsedTaskDto(2, "6*2+3-4", 22m),
                    ])
                ])
            ]));

        var result = await _service.ProcessUploadAsync(upload);

        Assert.Equal("11111", result.TeacherId);
        Assert.Equal(2, result.StudentsProcessed);
        Assert.Equal(2, result.ExamsCreated);
        Assert.Equal(4, result.TotalTasks);
        Assert.Equal(2, result.CorrectCount);
        Assert.Equal(2, result.IncorrectCount);
        Assert.Empty(result.Warnings);

        var correctStudent = await _service.GetStudentExamsAsync("12345");
        Assert.NotNull(correctStudent);
        Assert.Equal(2, Assert.Single(correctStudent!.Exams).CorrectCount);

        var incorrectStudent = await _service.GetStudentExamsAsync("54321");
        Assert.NotNull(incorrectStudent);
        Assert.Equal(0, Assert.Single(incorrectStudent!.Exams).CorrectCount);
    }

    [Fact]
    public async Task ProcessUploadAsync_ReUpload_PreservesExamHistory()
    {
        await _service.ProcessUploadAsync(SingleStudentUpload(examNumber: 1));
        await _service.ProcessUploadAsync(SingleStudentUpload(examNumber: 2));

        var summary = await _service.GetStudentExamsAsync("12345");

        Assert.NotNull(summary);
        Assert.Equal(2, summary!.Exams.Count);
    }

    [Fact]
    public async Task ProcessUploadAsync_MalformedExpression_RecordsWarningButContinues()
    {
        var upload = new ParsedExamUploadDto(
            new ParsedTeacherDto("11111",
            [
                new ParsedStudentDto("12345",
                [
                    new ParsedExamDto(1,
                    [
                        new ParsedTaskDto(1, "2+", 5m),
                        new ParsedTaskDto(2, "1+1", 2m),
                    ])
                ])
            ]));

        var result = await _service.ProcessUploadAsync(upload);

        Assert.Equal(2, result.TotalTasks);
        Assert.Equal(1, result.CorrectCount);
        Assert.Equal(1, result.IncorrectCount);
        Assert.Single(result.Warnings);
    }

    [Fact]
    public async Task GetStudentExamsAsync_UnknownStudent_ReturnsNull()
    {
        Assert.Null(await _service.GetStudentExamsAsync("unknown"));
    }

    [Fact]
    public async Task GetExamDetailAsync_ReturnsPerTaskBreakdown()
    {
        await _service.ProcessUploadAsync(SingleStudentUpload(examNumber: 1));

        var summary = await _service.GetStudentExamsAsync("12345");
        var examId = Assert.Single(summary!.Exams).ExamId;

        var detail = await _service.GetExamDetailAsync(examId);

        Assert.NotNull(detail);
        Assert.Equal(2, detail!.Tasks.Count);
        Assert.True(detail.Tasks[0].IsCorrect);
        Assert.False(detail.Tasks[1].IsCorrect);
    }

    [Fact]
    public async Task GetExamDetailAsync_UnknownExam_ReturnsNull()
    {
        Assert.Null(await _service.GetExamDetailAsync(999));
    }

    [Fact]
    public async Task GetTeacherStudentsAsync_ReturnsStudentsWithExamCounts()
    {
        await _service.ProcessUploadAsync(SingleStudentUpload(examNumber: 1));

        var result = await _service.GetTeacherStudentsAsync("11111");

        Assert.NotNull(result);
        var student = Assert.Single(result!.Students);
        Assert.Equal("12345", student.StudentId);
        Assert.Equal(1, student.ExamCount);
    }

    [Fact]
    public async Task GetTeacherStudentsAsync_UnknownTeacher_ReturnsNull()
    {
        Assert.Null(await _service.GetTeacherStudentsAsync("unknown"));
    }

    private static ParsedExamUploadDto SingleStudentUpload(int examNumber) =>
        new(new ParsedTeacherDto("11111",
        [
            new ParsedStudentDto("12345",
            [
                new ParsedExamDto(examNumber,
                [
                    new ParsedTaskDto(1, "(2+3)*4", 20m),
                    new ParsedTaskDto(2, "10/4", 2m),
                ])
            ])
        ]));
}
