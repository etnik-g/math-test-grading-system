using System.Globalization;
using MathTestGrading.MathProcessor.Exceptions;

namespace MathTestGrading.MathProcessor.Tests;

public class ExpressionEvaluatorTests
{
    private readonly ExpressionEvaluator _evaluator = new();

    [Theory]
    [InlineData("2+3", "5")]
    [InlineData("5-2", "3")]
    [InlineData("4*3", "12")]
    [InlineData("10/2", "5")]
    [InlineData("2+3*4", "14")]
    [InlineData("2*3+4", "10")]
    [InlineData("2+3/6-4", "-1.5")] // example expression from the task ticket
    [InlineData("6*2+3-4", "11")] // example expression from the task ticket
    [InlineData("(2+3)*4", "20")]
    [InlineData("-5+3", "-2")]
    [InlineData("2*-3", "-6")]
    [InlineData("5--3", "8")]
    [InlineData("2.5*2", "5.0")]
    [InlineData("1.1+2.2", "3.3")]
    [InlineData(" 2 + 3 / 6 - 4 ", "-1.5")]
    public void Evaluate_ReturnsExpectedResult(string expression, string expected)
    {
        decimal result = _evaluator.Evaluate(expression);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), result);
    }

    [Theory]
    [InlineData("5/0")]
    [InlineData("1+5/(2-2)")]
    [InlineData("4/0*2")]
    public void Evaluate_DivisionByZero_ThrowsDivideByZeroExpressionException(string expression)
    {
        Assert.Throws<DivideByZeroExpressionException>(() => _evaluator.Evaluate(expression));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("2+")]
    [InlineData("2+*3")]
    [InlineData("abc")]
    [InlineData("2+(3")]
    [InlineData("2+3)")]
    [InlineData("2 3")]
    public void Evaluate_MalformedExpression_ThrowsInvalidExpressionSyntaxException(string expression)
    {
        Assert.Throws<InvalidExpressionSyntaxException>(() => _evaluator.Evaluate(expression));
    }
}
