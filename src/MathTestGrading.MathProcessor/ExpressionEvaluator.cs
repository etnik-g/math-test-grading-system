using MathTestGrading.MathProcessor.Exceptions;

namespace MathTestGrading.MathProcessor;

/// <summary>
/// Recursive-descent implementation of <see cref="IExpressionEvaluator"/>.
/// </summary>
/// <remarks>
/// Grammar (standard precedence, left-associative):
/// <code>
/// expression := term (('+' | '-') term)*
/// term       := factor (('*' | '/') factor)*
/// factor     := ('+' | '-')? primary
/// primary    := NUMBER | '(' expression ')'
/// </code>
/// </remarks>
public sealed class ExpressionEvaluator : IExpressionEvaluator
{
    public decimal Evaluate(string expression)
    {
        var parser = new Parser(expression);
        decimal result = parser.ParseExpression();
        parser.ExpectEndOfInput();
        return result;
    }

    /// <summary>Per-call parser state, kept out of <see cref="ExpressionEvaluator"/> so it stays stateless/thread-safe.</summary>
    private sealed class Parser
    {
        private readonly Tokenizer _tokenizer;
        private Token _current;

        public Parser(string expression)
        {
            _tokenizer = new Tokenizer(expression);
            _current = _tokenizer.NextToken();
        }

        public decimal ParseExpression()
        {
            decimal value = ParseTerm();

            while (_current.Type is TokenType.Plus or TokenType.Minus)
            {
                TokenType op = _current.Type;
                Advance();
                decimal right = ParseTerm();
                value = op == TokenType.Plus ? value + right : value - right;
            }

            return value;
        }

        private decimal ParseTerm()
        {
            decimal value = ParseFactor();

            while (_current.Type is TokenType.Star or TokenType.Slash)
            {
                TokenType op = _current.Type;
                Advance();
                decimal right = ParseFactor();

                if (op == TokenType.Star)
                {
                    value *= right;
                }
                else
                {
                    if (right == 0m)
                    {
                        throw new DivideByZeroExpressionException("Division by zero.");
                    }

                    value /= right;
                }
            }

            return value;
        }

        private decimal ParseFactor()
        {
            if (_current.Type == TokenType.Plus)
            {
                Advance();
                return ParseFactor();
            }

            if (_current.Type == TokenType.Minus)
            {
                Advance();
                return -ParseFactor();
            }

            return ParsePrimary();
        }

        private decimal ParsePrimary()
        {
            switch (_current.Type)
            {
                case TokenType.Number:
                    decimal value = _current.Value;
                    Advance();
                    return value;

                case TokenType.LeftParen:
                    Advance();
                    decimal inner = ParseExpression();
                    if (_current.Type != TokenType.RightParen)
                    {
                        throw new InvalidExpressionSyntaxException(
                            $"Expected ')' at position {_current.Position}.");
                    }
                    Advance();
                    return inner;

                default:
                    throw new InvalidExpressionSyntaxException(
                        $"Expected a number or '(' at position {_current.Position}.");
            }
        }

        public void ExpectEndOfInput()
        {
            if (_current.Type != TokenType.EndOfInput)
            {
                throw new InvalidExpressionSyntaxException(
                    $"Unexpected trailing token at position {_current.Position}.");
            }
        }

        private void Advance() => _current = _tokenizer.NextToken();
    }
}
