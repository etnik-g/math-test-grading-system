namespace MathTestGrading.MathProcessor.Exceptions;

/// <summary>
/// Base type for all errors raised while parsing or evaluating an arithmetic expression.
/// </summary>
public abstract class MathExpressionException : Exception
{
    protected MathExpressionException(string message) : base(message)
    {
    }
}
