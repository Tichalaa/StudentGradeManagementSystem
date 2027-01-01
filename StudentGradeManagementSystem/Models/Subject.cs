namespace StudentGradeManagementSystem.Models;

public class Subject
{
    public int Id { get; set; }

    public string SubjectCode { get; set; } = string.Empty;

    public string SubjectName { get; set; } = string.Empty;

    public int CreditHours { get; set; }
}