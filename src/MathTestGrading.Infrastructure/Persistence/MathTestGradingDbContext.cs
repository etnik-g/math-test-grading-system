using MathTestGrading.Domain;
using Microsoft.EntityFrameworkCore;

namespace MathTestGrading.Infrastructure.Persistence;

public sealed class MathTestGradingDbContext(DbContextOptions<MathTestGradingDbContext> options)
    : DbContext(options)
{
    public DbSet<Teacher> Teachers => Set<Teacher>();

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Exam> Exams => Set<Exam>();

    public DbSet<ExamTask> ExamTasks => Set<ExamTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>(teacher =>
        {
            teacher.HasKey(t => t.Id);
            teacher.Property(t => t.Id).HasMaxLength(64);
            teacher.Property(t => t.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Student>(student =>
        {
            student.HasKey(s => s.Id);
            student.Property(s => s.Id).HasMaxLength(64);
            student.Property(s => s.Name).HasMaxLength(200);

            student.HasOne(s => s.Teacher)
                .WithMany(t => t.Students)
                .HasForeignKey(s => s.TeacherId);
        });

        modelBuilder.Entity<Exam>(exam =>
        {
            exam.HasOne(e => e.Student)
                .WithMany(s => s.Exams)
                .HasForeignKey(e => e.StudentId);
        });

        modelBuilder.Entity<ExamTask>(task =>
        {
            task.Property(t => t.Expression).HasMaxLength(500);
            task.Property(t => t.StudentAnswer).HasPrecision(18, 6);
            task.Property(t => t.CorrectAnswer).HasPrecision(18, 6);

            task.HasOne(t => t.Exam)
                .WithMany(e => e.Tasks)
                .HasForeignKey(t => t.ExamId);
        });
    }
}
