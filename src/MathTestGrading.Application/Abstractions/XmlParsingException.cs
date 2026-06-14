namespace MathTestGrading.Application.Abstractions;

/// <summary>Thrown when an uploaded exam document is not well-formed or violates the exam XML schema.</summary>
public sealed class XmlParsingException : Exception
{
    public XmlParsingException(string message) : base(message)
    {
    }

    public XmlParsingException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
