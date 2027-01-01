namespace StudentGradeManagementSystem.Models;

public class StudentAssessmentMark
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int AssessmentId { get; set; }

    public decimal MarksObtained { get; set; }

    // Navigation properties
    public Student? Student { get; set; }

    public Assessment? Assessment { get; set; }
}