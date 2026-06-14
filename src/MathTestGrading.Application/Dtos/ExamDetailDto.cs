namespace MathTestGrading.Application.Dtos;

/// <summary>The full per-task breakdown of a single graded exam attempt.</summary>
public sealed record ExamDetailDto(
    int ExamId,
    int ExamNumber,
    string StudentId,
    DateTime SubmittedAtUtc,
    List<ExamTaskResultDto> Tasks);

public sealed record ExamTaskResultDto(
    int TaskNumber,
    string Expression,
    decimal StudentAnswer,
    decimal CorrectAnswer,
    bool IsCorrect);
