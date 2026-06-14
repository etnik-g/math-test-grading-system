using MathTestGrading.Domain;
using MathTestGrading.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MathTestGrading.Infrastructure.Seed;

/// <summary>Idempotently seeds a demo teacher and students so the sample uploads can be tried immediately.</summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(MathTestGradingDbContext db, CancellationToken ct = default)
    {
        if (await db.Teachers.AnyAsync(ct))
        {
            return;
        }

        var teacher = new Teacher { Id = "11111" };
        teacher.Students.Add(new Student { Id = "00001", TeacherId = teacher.Id, Teacher = teacher });
        teacher.Students.Add(new Student { Id = "00002", TeacherId = teacher.Id, Teacher = teacher });
        teacher.Students.Add(new Student { Id = "00003", TeacherId = teacher.Id, Teacher = teacher });

        db.Teachers.Add(teacher);
        await db.SaveChangesAsync(ct);
    }
}
