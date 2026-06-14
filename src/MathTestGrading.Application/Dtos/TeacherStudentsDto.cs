namespace MathTestGrading.Application.Dtos;

/// <summary>The roster of students for a teacher, with each student's exam count.</summary>
public sealed record TeacherStudentsDto(
    string TeacherId,
    List<StudentSummaryDto> Students);

public sealed record StudentSummaryDto(
    string StudentId,
    string? Name,
    int ExamCount);
