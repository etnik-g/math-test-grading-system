namespace MathTestGrading.MathProcessor;

/// <summary>
/// A single lexical token produced by <see cref="Tokenizer"/>.
/// </summary>
/// <param name="Type">The kind of token.</param>
/// <param name="Value">The numeric value, set only when <paramref name="Type"/> is <see cref="TokenType.Number"/>.</param>
/// <param name="Position">The zero-based character offset where the token starts, used for error messages.</param>
public readonly record struct Token(TokenType Type, decimal Value, int Position);
