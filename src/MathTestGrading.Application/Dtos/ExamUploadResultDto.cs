namespace MathTestGrading.Application.Dtos;

/// <summary>Summary returned to the caller after processing and grading an exam upload.</summary>
public sealed record ExamUploadResultDto(
    string TeacherId,
    int StudentsProcessed,
    int ExamsCreated,
    int TotalTasks,
    int CorrectCount,
    int IncorrectCount,
    List<string> Warnings);
