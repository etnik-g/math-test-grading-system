namespace MathTestGrading.MathProcessor.Exceptions;

/// <summary>
/// Thrown when an expression performs a division (or modulo) by zero.
/// </summary>
public sealed class DivideByZeroExpressionException : MathExpressionException
{
    public DivideByZeroExpressionException(string message) : base(message)
    {
    }
}
