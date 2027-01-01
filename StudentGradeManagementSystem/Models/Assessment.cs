namespace StudentGradeManagementSystem.Models;

public class Assessment
{
    public int Id { get; set; }

    public int SubjectId { get; set; }

    public string AssessmentName { get; set; } = string.Empty;

    public decimal MaxMarks { get; set; }

    public decimal Weighting { get; set; }

    public Subject? Subject { get; set; }
}