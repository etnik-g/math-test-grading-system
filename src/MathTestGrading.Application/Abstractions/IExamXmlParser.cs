using MathTestGrading.Application.Dtos;

namespace MathTestGrading.Application.Abstractions;

/// <summary>Parses and validates an exam upload XML document.</summary>
public interface IExamXmlParser
{
    /// <exception cref="XmlParsingException">The document is not well-formed or does not match the expected exam schema.</exception>
    ParsedExamUploadDto Parse(Stream xmlStream);
}
