using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using MathTestGrading.Application.Abstractions;
using MathTestGrading.Application.Dtos;

namespace MathTestGrading.Infrastructure.Xml;

/// <summary>
/// Parses and validates a teacher's exam upload XML document against <c>docs/exam-schema.xsd</c>
/// (embedded as a resource), then splits each &lt;Task&gt;'s "EXPRESSION = ANSWER" text content.
/// </summary>
public sealed class ExamXmlParser : IExamXmlParser
{
    private const string SchemaResourceName = "MathTestGrading.Infrastructure.Xml.exam-schema.xsd";

    private static readonly XmlSchemaSet Schema = LoadSchema();

    public ParsedExamUploadDto Parse(Stream xmlStream)
    {
        XDocument document;
        try
        {
            document = XDocument.Load(xmlStream);
        }
        catch (XmlException ex)
        {
            throw new XmlParsingException($"The uploaded file is not well-formed XML: {ex.Message}", ex);
        }

        var validationErrors = new List<string>();
        document.Validate(Schema, (_, e) => validationErrors.Add(e.Message));
        if (validationErrors.Count > 0)
        {
            throw new XmlParsingException(
                "The uploaded file does not match the expected exam schema: " + string.Join("; ", validationErrors));
        }

        var teacherElement = document.Root!.Element("Teacher")!;
        var teacherId = teacherElement.Attribute("Id")!.Value;

        var students = new List<ParsedStudentDto>();
        foreach (var studentElement in teacherElement.Element("Students")!.Elements("Student"))
        {
            var studentId = studentElement.Attribute("Id")!.Value;
            var exams = new List<ParsedExamDto>();

            foreach (var examElement in studentElement.Elements("Exam"))
            {
                var examNumber = int.Parse(examElement.Attribute("Id")!.Value, CultureInfo.InvariantCulture);
                var tasks = new List<ParsedTaskDto>();

                foreach (var taskElement in examElement.Elements("Task"))
                {
                    var taskNumber = int.Parse(taskElement.Attribute("Id")!.Value, CultureInfo.InvariantCulture);
                    tasks.Add(ParseTask(taskNumber, taskElement.Value, studentId, examNumber));
                }

                exams.Add(new ParsedExamDto(examNumber, tasks));
            }

            students.Add(new ParsedStudentDto(studentId, exams));
        }

        return new ParsedExamUploadDto(new ParsedTeacherDto(teacherId, students));
    }

    private static ParsedTaskDto ParseTask(int taskNumber, string text, string studentId, int examNumber)
    {
        var parts = text.Split('=', 2);
        if (parts.Length != 2)
        {
            throw new XmlParsingException(
                $"Student '{studentId}', Exam {examNumber}, Task {taskNumber}: expected 'EXPRESSION = ANSWER' but found '{text.Trim()}'.");
        }

        var expression = parts[0].Trim();
        var answerText = parts[1].Trim();

        if (!decimal.TryParse(answerText, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var studentAnswer))
        {
            throw new XmlParsingException(
                $"Student '{studentId}', Exam {examNumber}, Task {taskNumber}: '{answerText}' is not a valid decimal number.");
        }

        return new ParsedTaskDto(taskNumber, expression, studentAnswer);
    }

    private static XmlSchemaSet LoadSchema()
    {
        var assembly = typeof(ExamXmlParser).Assembly;
        using var stream = assembly.GetManifestResourceStream(SchemaResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{SchemaResourceName}' was not found.");

        using var reader = XmlReader.Create(stream);
        var schemaSet = new XmlSchemaSet();
        schemaSet.Add(null, reader);
        schemaSet.Compile();
        return schemaSet;
    }
}
