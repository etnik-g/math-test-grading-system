using MathTestGrading.Application.Common;
using MathTestGrading.Application.Dtos;
using MathTestGrading.Application.Grading;
using MathTestGrading.Domain;
using MathTestGrading.Infrastructure.Persistence;
using MathTestGrading.MathProcessor;
using MathTestGrading.MathProcessor.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MathTestGrading.Infrastructure.Grading;

public sealed class ExamGradingService(MathTestGradingDbContext db, IExpressionEvaluator evaluator) : IExamGradingService
{
    public async Task<ExamUploadResultDto> ProcessUploadAsync(ParsedExamUploadDto upload, CancellationToken ct = default)
    {
        var teacher = await db.Teachers.FirstOrDefaultAsync(t => t.Id == upload.Teacher.Id, ct);
        if (teacher is null)
        {
            teacher = new Teacher { Id = upload.Teacher.Id };
            db.Teachers.Add(teacher);
        }

        var examsCreated = 0;
        var totalTasks = 0;
        var correctCount = 0;
        var warnings = new List<string>();

        foreach (var parsedStudent in upload.Teacher.Students)
        {
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == parsedStudent.Id, ct);
            if (student is null)
            {
                student = new Student { Id = parsedStudent.Id, TeacherId = teacher.Id, Teacher = teacher };
                db.Students.Add(student);
            }

            foreach (var parsedExam in parsedStudent.Exams)
            {
                var exam = new Exam
                {
                    ExamNumber = parsedExam.ExamNumber,
                    StudentId = student.Id,
                    Student = student,
                    SubmittedAtUtc = DateTime.UtcNow,
                };

                foreach (var parsedTask in parsedExam.Tasks)
                {
                    decimal correctAnswer;
                    bool isCorrect;

                    try
                    {
                        correctAnswer = evaluator.Evaluate(parsedTask.Expression);
                        isCorrect = Math.Abs(correctAnswer - parsedTask.StudentAnswer) <= GradingOptions.Tolerance;
                    }
                    catch (MathExpressionException ex)
                    {
                        correctAnswer = 0m;
                        isCorrect = false;
                        warnings.Add(
                            $"Student {student.Id}, Exam {parsedExam.ExamNumber}, Task {parsedTask.TaskNumber}: " +
                            $"could not grade expression '{parsedTask.Expression}' ({ex.Message})");
                    }

                    exam.Tasks.Add(new ExamTask
                    {
                        TaskNumber = parsedTask.TaskNumber,
                        Expression = parsedTask.Expression,
                        StudentAnswer = parsedTask.StudentAnswer,
                        CorrectAnswer = correctAnswer,
                        IsCorrect = isCorrect,
                    });

                    totalTasks++;
                    if (isCorrect)
                    {
                        correctCount++;
                    }
                }

                db.Exams.Add(exam);
                examsCreated++;
            }
        }

        await db.SaveChangesAsync(ct);

        return new ExamUploadResultDto(
            teacher.Id,
            upload.Teacher.Students.Count,
            examsCreated,
            totalTasks,
            correctCount,
            totalTasks - correctCount,
            warnings);
    }

    public async Task<StudentExamSummaryDto?> GetStudentExamsAsync(string studentId, CancellationToken ct = default)
    {
        var student = await db.Students.FirstOrDefaultAsync(s => s.Id == studentId, ct);
        if (student is null)
        {
            return null;
        }

        var exams = await db.Exams
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Tasks)
            .OrderByDescending(e => e.SubmittedAtUtc)
            .ThenByDescending(e => e.Id)
            .ToListAsync(ct);

        return new StudentExamSummaryDto(
            student.Id,
            student.Name,
            exams
                .Select(e => new ExamSummaryDto(
                    e.Id,
                    e.ExamNumber,
                    e.SubmittedAtUtc,
                    e.Tasks.Count,
                    e.Tasks.Count(t => t.IsCorrect)))
                .ToList());
    }

    public async Task<ExamDetailDto?> GetExamDetailAsync(int examId, CancellationToken ct = default)
    {
        var exam = await db.Exams
            .Include(e => e.Tasks)
            .FirstOrDefaultAsync(e => e.Id == examId, ct);

        if (exam is null)
        {
            return null;
        }

        return new ExamDetailDto(
            exam.Id,
            exam.ExamNumber,
            exam.StudentId,
            exam.SubmittedAtUtc,
            exam.Tasks
                .OrderBy(t => t.TaskNumber)
                .Select(t => new ExamTaskResultDto(t.TaskNumber, t.Expression, t.StudentAnswer, t.CorrectAnswer, t.IsCorrect))
                .ToList());
    }

    public async Task<TeacherStudentsDto?> GetTeacherStudentsAsync(string teacherId, CancellationToken ct = default)
    {
        var teacher = await db.Teachers
            .Include(t => t.Students)
                .ThenInclude(s => s.Exams)
            .FirstOrDefaultAsync(t => t.Id == teacherId, ct);

        if (teacher is null)
        {
            return null;
        }

        return new TeacherStudentsDto(
            teacher.Id,
            teacher.Students
                .Select(s => new StudentSummaryDto(s.Id, s.Name, s.Exams.Count))
                .ToList());
    }
}
