using System.Globalization;
using MathTestGrading.MathProcessor.Exceptions;

namespace MathTestGrading.MathProcessor;

/// <summary>
/// Splits an arithmetic expression into a stream of <see cref="Token"/>s.
/// Recognizes integer/decimal numbers, +, -, *, /, parentheses, and ignores whitespace.
/// </summary>
internal sealed class Tokenizer
{
    private readonly string _expression;
    private int _position;

    public Tokenizer(string expression)
    {
        _expression = expression;
    }

    /// <summary>Reads and consumes the next token from the expression.</summary>
    public Token NextToken()
    {
        SkipWhitespace();

        if (_position >= _expression.Length)
        {
            return new Token(TokenType.EndOfInput, 0m, _position);
        }

        int start = _position;
        char current = _expression[_position];

        switch (current)
        {
            case '+': _position++; return new Token(TokenType.Plus, 0m, start);
            case '-': _position++; return new Token(TokenType.Minus, 0m, start);
            case '*': _position++; return new Token(TokenType.Star, 0m, start);
            case '/': _position++; return new Token(TokenType.Slash, 0m, start);
            case '(': _position++; return new Token(TokenType.LeftParen, 0m, start);
            case ')': _position++; return new Token(TokenType.RightParen, 0m, start);
        }

        if (char.IsDigit(current) || current == '.')
        {
            return ReadNumber(start);
        }

        throw new InvalidExpressionSyntaxException($"Unexpected character '{current}' at position {start}.");
    }

    private Token ReadNumber(int start)
    {
        bool hasDecimalPoint = false;

        while (_position < _expression.Length)
        {
            char c = _expression[_position];

            if (char.IsDigit(c))
            {
                _position++;
            }
            else if (c == '.' && !hasDecimalPoint)
            {
                hasDecimalPoint = true;
                _position++;
            }
            else
            {
                break;
            }
        }

        string text = _expression[start.._position];

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value))
        {
            throw new InvalidExpressionSyntaxException($"'{text}' at position {start} is not a valid number.");
        }

        return new Token(TokenType.Number, value, start);
    }

    private void SkipWhitespace()
    {
        while (_position < _expression.Length && char.IsWhiteSpace(_expression[_position]))
        {
            _position++;
        }
    }
}
