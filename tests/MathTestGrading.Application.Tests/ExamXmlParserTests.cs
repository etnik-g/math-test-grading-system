using System.Text;
using MathTestGrading.Application.Abstractions;
using MathTestGrading.Application.Dtos;
using MathTestGrading.Infrastructure.Xml;

namespace MathTestGrading.Application.Tests;

public sealed class ExamXmlParserTests
{
    [Fact]
    public void Parse_MassExamUpload_ReturnsExpectedShape()
    {
        var result = ParseSample("mass-exam-upload.xml");

        Assert.Equal("11111", result.Teacher.Id);
        Assert.Equal(3, result.Teacher.Students.Count);

        var student1 = result.Teacher.Students[0];
        Assert.Equal("00001", student1.Id);
        var exam1 = Assert.Single(student1.Exams);
        Assert.Equal(1, exam1.ExamNumber);
        Assert.Equal(5, exam1.Tasks.Count);
        Assert.Equal("2+3*4", exam1.Tasks[0].Expression);
        Assert.Equal(14m, exam1.Tasks[0].StudentAnswer);
        Assert.Equal("6*2+3-4", exam1.Tasks[4].Expression);
        Assert.Equal(11m, exam1.Tasks[4].StudentAnswer);

        var student2 = result.Teacher.Students[1];
        Assert.Equal("00002", student2.Id);
        Assert.Equal(5, student2.Exams[0].Tasks.Count);
        Assert.Equal(0m, student2.Exams[0].Tasks[0].StudentAnswer);

        var student3 = result.Teacher.Students[2];
        Assert.Equal("00003", student3.Id);
        Assert.Equal(5, student3.Exams[0].Tasks.Count);
    }

    [Fact]
    public void Parse_SingleStudentExam_ReturnsExpectedShape()
    {
        var result = ParseSample("single-student-exam.xml");

        Assert.Equal("11111", result.Teacher.Id);
        var student = Assert.Single(result.Teacher.Students);
        Assert.Equal("00001", student.Id);
        var exam = Assert.Single(student.Exams);
        Assert.Equal(2, exam.ExamNumber);
        Assert.Equal(5, exam.Tasks.Count);
        Assert.Equal("2+3*4", exam.Tasks[0].Expression);
        Assert.Equal(14m, exam.Tasks[0].StudentAnswer);
    }

    [Fact]
    public void Parse_NotWellFormedXml_ThrowsXmlParsingException()
    {
        using var stream = ToStream("<TeacherExport><Teacher Id=\"1\">");

        Assert.Throws<XmlParsingException>(() => new ExamXmlParser().Parse(stream));
    }

    [Fact]
    public void Parse_SchemaInvalidXml_ThrowsXmlParsingException()
    {
        const string xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <TeacherExport>
              <Teacher Id="11111">
                <Students>
                  <Student Id="12345">
                    <Exam Id="1">
                      <Task>2+2 = 4</Task>
                    </Exam>
                  </Student>
                </Students>
              </Teacher>
            </TeacherExport>
            """;

        using var stream = ToStream(xml);

        Assert.Throws<XmlParsingException>(() => new ExamXmlParser().Parse(stream));
    }

    [Fact]
    public void Parse_TaskWithoutEqualsSign_ThrowsXmlParsingException()
    {
        const string xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <TeacherExport>
              <Teacher Id="11111">
                <Students>
                  <Student Id="12345">
                    <Exam Id="1">
                      <Task Id="1">2+2</Task>
                    </Exam>
                  </Student>
                </Students>
              </Teacher>
            </TeacherExport>
            """;

        using var stream = ToStream(xml);

        Assert.Throws<XmlParsingException>(() => new ExamXmlParser().Parse(stream));
    }

    [Fact]
    public void Parse_TaskWithNonNumericAnswer_ThrowsXmlParsingException()
    {
        const string xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <TeacherExport>
              <Teacher Id="11111">
                <Students>
                  <Student Id="12345">
                    <Exam Id="1">
                      <Task Id="1">2+2 = four</Task>
                    </Exam>
                  </Student>
                </Students>
              </Teacher>
            </TeacherExport>
            """;

        using var stream = ToStream(xml);

        Assert.Throws<XmlParsingException>(() => new ExamXmlParser().Parse(stream));
    }

    private static ParsedExamUploadDto ParseSample(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Samples", fileName);
        using var stream = File.OpenRead(path);
        return new ExamXmlParser().Parse(stream);
    }

    private static MemoryStream ToStream(string xml) => new(Encoding.UTF8.GetBytes(xml));
}
