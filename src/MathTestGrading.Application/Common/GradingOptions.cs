namespace MathTestGrading.Application.Common;

/// <summary>Shared constants used when grading exam tasks.</summary>
public static class GradingOptions
{
    /// <summary>
    /// Maximum allowed absolute difference between a student's stated answer and the
    /// independently computed answer for the task to still be considered correct.
    /// </summary>
    public const decimal Tolerance = 0.0001m;
}
