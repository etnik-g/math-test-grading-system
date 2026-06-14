namespace MathTestGrading.Domain;

/// <summary>A student, identified by the external ID supplied in the uploaded XML.</summary>
public class Student
{
    public string Id { get; set; } = default!;

    public string? Name { get; set; }

    public string TeacherId { get; set; } = default!;

    public Teacher Teacher { get; set; } = default!;

    public List<Exam> Exams { get; set; } = [];
}
