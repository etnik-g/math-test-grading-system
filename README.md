# Math Test Grading System

A small system for teachers to upload student math exams (as XML) and have them
**automatically graded**, with a minimal web UI for students to review their results and a
documented REST API for third-party integrations.

Built with **.NET 8**, **ASP.NET Core (Razor Pages + Web API)**, **EF Core / SQLite**, and **xUnit**.

---

## 1. What it does

1. A **teacher** exports their students' exams as a single XML file (one file can contain many
   students, each with one or more exams — a "mass upload").
2. The system **parses and validates** the XML against an XSD schema, then **independently
   evaluates** every task's arithmetic expression and compares it to the student's stated answer.
3. Results (per task, per exam, per student) are stored, preserving full history across
   re-uploads.
4. A **student** can look up their results by Student ID and drill into any exam to see exactly
   which tasks were correct/incorrect, with the expected vs. given answer.
5. A **REST API** (documented via Swagger/OpenAPI) exposes the same capabilities for third-party
   systems — upload, per-exam detail, per-student history, per-teacher roster.
6. The arithmetic engine is a **standalone, dependency-free library**
   (`MathTestGrading.MathProcessor`) that can be unit-tested and reused independently of the web
   app or database.

---

## 2. Architecture

```
MathTestGrading.Web  ──▶  MathTestGrading.Infrastructure  ──▶  MathTestGrading.Application
                                       │                                  ▲
                                       ▼                                  │
                              MathTestGrading.Domain          (contracts: DTOs, IExamXmlParser,
                              MathTestGrading.MathProcessor     IExamGradingService, GradingOptions)
```

| Project | Responsibility | Depends on |
|---|---|---|
| **MathTestGrading.MathProcessor** | Tokenizer + recursive-descent expression evaluator (`+ - * /`, parentheses, decimals, correct operator precedence). Zero dependencies. | — |
| **MathTestGrading.Domain** | Plain POCO entities: `Teacher`, `Student`, `Exam`, `ExamTask`. | — |
| **MathTestGrading.Application** | DTOs, the `IExamXmlParser` / `IExamGradingService` contracts, and `GradingOptions`. A dependency-free "contract" layer. | — |
| **MathTestGrading.Infrastructure** | EF Core `DbContext` + SQLite, `ExamGradingService` (grading + persistence, using the `DbContext` directly), XML parser (XSD-validated), database seeder, DI wiring. | Application, Domain, MathProcessor |
| **MathTestGrading.Web** | ASP.NET Core host: REST API controllers (Swagger-documented) + Razor Pages UI. Wires everything together via DI. | Infrastructure, Application |

There is no separate repository/unit-of-work layer: EF Core's `DbContext`/`DbSet<T>` already
**are** that abstraction, so `ExamGradingService` queries and persists through the `DbContext`
directly. `IExamGradingService` stays in Application so the Web layer depends only on a
contract, not on EF Core.

### Tests

| Project | What it covers |
|---|---|
| `MathTestGrading.MathProcessor.Tests` | The expression evaluator in isolation: precedence, parentheses, unary minus, decimals, divide-by-zero, malformed input. |
| `MathTestGrading.Application.Tests` | XML parsing (valid/invalid/schema-violating files) and `ExamGradingService` against a real in-memory SQLite database (grading correctness, re-upload history, malformed-expression warnings, unknown-ID lookups). |
| `MathTestGrading.Web.Tests` | End-to-end HTTP tests via `WebApplicationFactory`: upload → grade → query, REST API status codes, and Swagger availability. |

---

## 3. Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build & test everything

```bash
dotnet build MathTestGrading.slnx
dotnet test MathTestGrading.slnx
```

### Run the app

```bash
dotnet run --project src/MathTestGrading.Web
```

On first run, the app **automatically applies EF Core migrations** and **seeds demo data**:

- Teacher `11111`
- Students `00001`, `00002`, and `00003` (initially with no exams)

The app listens on `http://localhost:5092` (HTTP) / `https://localhost:7206` (HTTPS). Open it in
a browser:

- **`/`** — Home page with links to the Teacher and Student areas and the API docs.
- **`/Teacher/Upload`** — Upload an exam XML file and see the grading summary.
- **`/Student/Analytics?studentId=00001`** — View a student's exam history and per-task detail.
- **`/swagger`** — Interactive REST API documentation.

The SQLite database file (`mathtestgrading.db`) is created in the `MathTestGrading.Web` working
directory and is git-ignored.

---

## 4. The exam XML format

Each upload is a single XML document describing one teacher, one or more students, and one or
more exams per student. The schema is defined in [`docs/exam-schema.xsd`](docs/exam-schema.xsd)
and enforced on every upload.

```xml
<?xml version="1.0" encoding="utf-8"?>
<TeacherExport>
  <Teacher Id="11111">
    <Students>
      <Student Id="00001">
        <Exam Id="1">
          <Task Id="1">2+3*4 = 14</Task>
          <Task Id="2">(2+3)*4 = 20</Task>
          <Task Id="3">10/4 = 2.5</Task>
          <Task Id="4">2+3/6-4 = -1.5</Task>
          <Task Id="5">6*2+3-4 = 11</Task>
        </Exam>
      </Student>
      <Student Id="00002">
        <Exam Id="1">
          <Task Id="1">2+3*4 = 0</Task>
          <Task Id="2">(2+3)*4 = 0</Task>
          <Task Id="3">10/4 = 0</Task>
          <Task Id="4">2+3/6-4 = 0</Task>
          <Task Id="5">6*2+3-4 = 0</Task>
        </Exam>
      </Student>
      <Student Id="00003">
        <Exam Id="1">
          <Task Id="1">2+3*4 = 14</Task>
          <Task Id="2">(2+3)*4 = 20</Task>
          <Task Id="3">10/4 = 2.5</Task>
          <Task Id="4">2+3/6-4 = 0</Task>
          <Task Id="5">6*2+3-4 = 0</Task>
        </Exam>
      </Student>
    </Students>
  </Teacher>
</TeacherExport>
```

Each `<Task>` element's text is `"EXPRESSION = STUDENT_ANSWER"`. The server evaluates
`EXPRESSION` independently and compares it to `STUDENT_ANSWER` (tolerance `0.0001`) to decide
`IsCorrect`.

Two ready-to-use sample files are included (also linked from the Upload page):

- [`docs/samples/mass-exam-upload.xml`](docs/samples/mass-exam-upload.xml) — three students with
  5 tasks each: `00001` (all correct), `00002` (all incorrect), and `00003` (3 correct / 2
  incorrect).
- [`docs/samples/single-student-exam.xml`](docs/samples/single-student-exam.xml) — a second exam
  (5 tasks, 4 correct / 1 incorrect) for student `00001`, demonstrating re-upload history.

Uploading the same teacher/student/exam IDs again **does not overwrite** previous results — a
new `Exam` (with its own tasks and timestamp) is created each time, so a student's full history
is preserved.

---

## 5. Try it out

### Via the UI

1. Run the app (`dotnet run --project src/MathTestGrading.Web`) and open `http://localhost:5092`.
2. Go to **Upload Exams**, choose `docs/samples/mass-exam-upload.xml` (or use the sample link on
   the page) and submit. You should see: 3 students processed, 3 exams created, 15 tasks graded
   (8 correct / 7 incorrect).
3. Go to **My Results**, enter Student ID `00001`, and submit. You'll see one exam with a score
   of `5/5`. Click **View Details** to see the per-task breakdown.
4. Enter Student ID `00002` to see the all-incorrect exam (`0/5`), or `00003` for a mixed result
   (`3/5`).

### Via the REST API

Full interactive documentation is available at `http://localhost:5092/swagger`.

| Method & route | Description | Success | Failure |
|---|---|---|---|
| `POST /api/exams/upload` | Upload a teacher's exam XML (`multipart/form-data`, field name `file`). Parses, validates, grades, and persists everything in the file. | `200 OK` with a grading summary | `400 Bad Request` (empty file, malformed XML, schema violation, unparsable task) |
| `GET /api/exams/{examId}` | Per-task breakdown of one exam attempt. | `200 OK` | `404 Not Found` |
| `GET /api/students/{studentId}/exams` | A student's exam history (most recent first), with per-exam scores. | `200 OK` | `404 Not Found` |
| `GET /api/teachers/{teacherId}/students` | A teacher's roster with each student's exam count. | `200 OK` | `404 Not Found` |

#### Upload and grade

```bash
curl -F "file=@docs/samples/mass-exam-upload.xml;type=text/xml" \
     http://localhost:5092/api/exams/upload
```

```json
{
  "teacherId": "11111",
  "studentsProcessed": 3,
  "examsCreated": 3,
  "totalTasks": 15,
  "correctCount": 8,
  "incorrectCount": 7,
  "warnings": []
}
```

#### A student's history

```bash
curl http://localhost:5092/api/students/00001/exams
```

```json
{
  "studentId": "00001",
  "studentName": null,
  "exams": [
    { "examId": 1, "examNumber": 1, "submittedAtUtc": "2026-06-14T19:19:19.26Z", "totalTasks": 5, "correctCount": 5 }
  ]
}
```

#### Per-task detail

```bash
curl http://localhost:5092/api/exams/1
```

```json
{
  "examId": 1,
  "examNumber": 1,
  "studentId": "00001",
  "submittedAtUtc": "2026-06-14T19:19:19.26Z",
  "tasks": [
    { "taskNumber": 1, "expression": "2+3*4", "studentAnswer": 14.0, "correctAnswer": 14.0, "isCorrect": true },
    { "taskNumber": 2, "expression": "(2+3)*4", "studentAnswer": 20.0, "correctAnswer": 20.0, "isCorrect": true },
    { "taskNumber": 3, "expression": "10/4", "studentAnswer": 2.5, "correctAnswer": 2.5, "isCorrect": true },
    { "taskNumber": 4, "expression": "2+3/6-4", "studentAnswer": -1.5, "correctAnswer": -1.5, "isCorrect": true },
    { "taskNumber": 5, "expression": "6*2+3-4", "studentAnswer": 11.0, "correctAnswer": 11.0, "isCorrect": true }
  ]
}
```

#### A teacher's roster

```bash
curl http://localhost:5092/api/teachers/11111/students
```

```json
{
  "teacherId": "11111",
  "students": [
    { "studentId": "00001", "name": null, "examCount": 1 },
    { "studentId": "00002", "name": null, "examCount": 1 },
    { "studentId": "00003", "name": null, "examCount": 1 }
  ]
}
```

---

## 6. The math processor

`MathTestGrading.MathProcessor` exposes a single interface:

```csharp
public interface IExpressionEvaluator
{
    decimal Evaluate(string expression);
}
```

It supports `+`, `-`, `*`, `/`, parentheses, unary `+`/`-`, and decimal numbers, with standard
precedence (multiplication/division before addition/subtraction) via a recursive-descent parser
operating entirely on `decimal` (no floating-point drift). It throws:

- `InvalidExpressionSyntaxException` — empty input, unbalanced parentheses, invalid characters,
  trailing tokens, etc.
- `DivideByZeroExpressionException` — division by zero.

This project has **no dependencies** on any other project in the solution and can be reused or
tested completely standalone.

---

## 7. Key assumptions & design decisions

- **Target framework**: `net8.0` (current LTS).
- **Corrected XML schema**: a single well-formed schema (`docs/exam-schema.xsd`) with consistent
  `Id` attributes is used as the source of truth, with sample files for both a single-student and
  a "mass" (multi-student) upload.
- **Re-upload semantics**: every upload creates **new** `Exam`/`ExamTask` rows — full history is
  preserved, with no merge/overwrite logic.
- **Grading**: all arithmetic uses `decimal` end-to-end; a student's answer is considered correct
  if it's within `0.0001` of the independently computed result (`GradingOptions.Tolerance`).
- **Partial-failure tolerance**: if one task's expression can't be evaluated, that task is marked
  incorrect and a warning is added to the upload result — the rest of the batch still processes
  successfully.
- **Timestamps**: stored and returned by the REST API in UTC (`submittedAtUtc`); the Razor Pages
  UI converts them to Central European time (CET/CEST) for display.
- **No authentication**: out of scope for this exercise. Teacher/Student "login" is just typing
  an ID into a form field. This is the natural place to add ASP.NET Core Identity / JWT auth
  later without touching the Application or Domain layers.
- **Single ASP.NET Core host**: one project (`MathTestGrading.Web`) serves both the REST API
  (Swagger-documented, for third parties) and the Razor Pages UI, calling the same
  `IExamGradingService` directly via DI.
- **Migrations**: EF Core migrations are applied automatically on startup
  (`db.Database.Migrate()`), followed by idempotent seeding of demo Teacher `11111` and Students
  `00001`/`00002`/`00003`.

---

## 8. Project layout

```
math-test-grading-system/
├── docs/
│   ├── exam-schema.xsd
│   └── samples/
│       ├── mass-exam-upload.xml
│       └── single-student-exam.xml
├── src/
│   ├── MathTestGrading.MathProcessor/
│   ├── MathTestGrading.Domain/
│   ├── MathTestGrading.Application/
│   ├── MathTestGrading.Infrastructure/
│   └── MathTestGrading.Web/
│       ├── Controllers/        (REST API)
│       └── Pages/               (Razor Pages UI)
└── tests/
    ├── MathTestGrading.MathProcessor.Tests/
    ├── MathTestGrading.Application.Tests/
    └── MathTestGrading.Web.Tests/
```
