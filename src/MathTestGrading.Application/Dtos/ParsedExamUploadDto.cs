namespace MathTestGrading.Application.Dtos;

/// <summary>The result of parsing an uploaded exam XML document, before grading.</summary>
public sealed record ParsedExamUploadDto(ParsedTeacherDto Teacher);

public sealed record ParsedTeacherDto(string Id, List<ParsedStudentDto> Students);

public sealed record ParsedStudentDto(string Id, List<ParsedExamDto> Exams);

public sealed record ParsedExamDto(int ExamNumber, List<ParsedTaskDto> Tasks);

/// <summary>One &lt;Task&gt; element, split into its expression and the student's stated answer.</summary>
public sealed record ParsedTaskDto(int TaskNumber, string Expression, decimal StudentAnswer);
