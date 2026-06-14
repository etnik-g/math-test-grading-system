namespace MathTestGrading.Domain;

/// <summary>
/// A single graded arithmetic task within an <see cref="Exam"/>, created from one
/// &lt;Task&gt; element whose text is "EXPRESSION = STUDENT_ANSWER".
/// </summary>
public class ExamTask
{
    public int Id { get; set; }

    public int ExamId { get; set; }

    public Exam Exam { get; set; } = default!;

    /// <summary>The task number as supplied in the XML (e.g. &lt;Task Id="1"&gt;).</summary>
    public int TaskNumber { get; set; }

    /// <summary>The arithmetic expression to the left of "=", e.g. "2+3/6-4".</summary>
    public string Expression { get; set; } = default!;

    /// <summary>The answer stated by the student, to the right of "=".</summary>
    public decimal StudentAnswer { get; set; }

    /// <summary>The result of independently evaluating <see cref="Expression"/>.</summary>
    public decimal CorrectAnswer { get; set; }

    public bool IsCorrect { get; set; }
}
