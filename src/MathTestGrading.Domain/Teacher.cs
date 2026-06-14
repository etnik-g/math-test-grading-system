namespace MathTestGrading.Domain;

/// <summary>A teacher, identified by the external ID supplied in the uploaded XML.</summary>
public class Teacher
{
    public string Id { get; set; } = default!;

    public string? Name { get; set; }

    public List<Student> Students { get; set; } = [];
}
