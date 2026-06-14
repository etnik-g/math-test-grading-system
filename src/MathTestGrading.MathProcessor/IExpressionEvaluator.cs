using MathTestGrading.MathProcessor.Exceptions;

namespace MathTestGrading.MathProcessor;

/// <summary>
/// Evaluates arithmetic expressions containing +, -, *, /, parentheses and decimal numbers,
/// using standard operator precedence (multiplication/division before addition/subtraction).
/// </summary>
public interface IExpressionEvaluator
{
    /// <summary>
    /// Evaluates <paramref name="expression"/> and returns its numeric result.
    /// </summary>
    /// <exception cref="InvalidExpressionSyntaxException">The expression is empty or malformed.</exception>
    /// <exception cref="DivideByZeroExpressionException">The expression divides by zero.</exception>
    decimal Evaluate(string expression);
}
