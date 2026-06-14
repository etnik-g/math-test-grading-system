namespace MathTestGrading.Domain;

/// <summary>
/// A single graded exam attempt for a student, created from one &lt;Exam&gt; element of an upload.
/// Each upload creates new <see cref="Exam"/> rows, preserving the full submission history.
/// </summary>
public class Exam
{
    public int Id { get; set; }

    /// <summary>The exam number as supplied in the XML (e.g. &lt;Exam Id="1"&gt;). Not unique on its own.</summary>
    public int ExamNumber { get; set; }

    public string StudentId { get; set; } = default!;

    public Student Student { get; set; } = default!;

    public DateTime SubmittedAtUtc { get; set; }

    public List<ExamTask> Tasks { get; set; } = [];
}
