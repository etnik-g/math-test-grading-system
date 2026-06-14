namespace MathTestGrading.MathProcessor;

/// <summary>
/// The kinds of tokens produced by <see cref="Tokenizer"/> when lexing an arithmetic expression.
/// </summary>
public enum TokenType
{
    Number,
    Plus,
    Minus,
    Star,
    Slash,
    LeftParen,
    RightParen,
    EndOfInput
}
