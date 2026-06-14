namespace MathTestGrading.MathProcessor.Exceptions;

/// <summary>
/// Thrown when an expression is empty, contains an unrecognized character, or does not
/// conform to the arithmetic expression grammar (e.g. unbalanced parentheses, missing operand).
/// </summary>
public sealed class InvalidExpressionSyntaxException : MathExpressionException
{
    public InvalidExpressionSyntaxException(string message) : base(message)
    {
    }
}
