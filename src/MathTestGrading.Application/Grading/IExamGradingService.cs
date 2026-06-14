using MathTestGrading.Application.Dtos;

namespace MathTestGrading.Application.Grading;

/// <summary>Grades parsed exam uploads and provides read access to grading results.</summary>
public interface IExamGradingService
{
    /// <summary>Persists the teacher/students from <paramref name="upload"/> and grades every task in every exam.</summary>
    Task<ExamUploadResultDto> ProcessUploadAsync(ParsedExamUploadDto upload, CancellationToken ct = default);

    /// <summary>Returns a student's exam history, or null if the student doesn't exist.</summary>
    Task<StudentExamSummaryDto?> GetStudentExamsAsync(string studentId, CancellationToken ct = default);

    /// <summary>Returns the per-task breakdown of one exam attempt, or null if it doesn't exist.</summary>
    Task<ExamDetailDto?> GetExamDetailAsync(int examId, CancellationToken ct = default);

    /// <summary>Returns a teacher's students and their exam counts, or null if the teacher doesn't exist.</summary>
    Task<TeacherStudentsDto?> GetTeacherStudentsAsync(string teacherId, CancellationToken ct = default);
}
