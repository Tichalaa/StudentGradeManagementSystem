using Microsoft.EntityFrameworkCore;
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<Assessment> Assessments => Set<Assessment>();

    public DbSet<StudentAssessmentMark> StudentAssessmentMarks =>
        Set<StudentAssessmentMark>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>()
            .HasIndex(s => s.StudentNumber)
            .IsUnique();

        modelBuilder.Entity<Subject>()
            .HasIndex(s => s.SubjectCode)
            .IsUnique();

        modelBuilder.Entity<Assessment>()
            .HasOne(a => a.Subject)
            .WithMany()
            .HasForeignKey(a => a.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentAssessmentMark>()
            .HasIndex(m => new { m.StudentId, m.AssessmentId })
            .IsUnique();

        modelBuilder.Entity<StudentAssessmentMark>()
            .HasOne(m => m.Student)
            .WithMany()
            .HasForeignKey(m => m.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StudentAssessmentMark>()
            .HasOne(m => m.Assessment)
            .WithMany()
            .HasForeignKey(m => m.AssessmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}