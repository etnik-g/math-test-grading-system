namespace MathTestGrading.Application.Dtos;

/// <summary>A student's exam history, most recent attempt first.</summary>
public sealed record StudentExamSummaryDto(
    string StudentId,
    string? StudentName,
    List<ExamSummaryDto> Exams);

public sealed record ExamSummaryDto(
    int ExamId,
    int ExamNumber,
    DateTime SubmittedAtUtc,
    int TotalTasks,
    int CorrectCount);
