namespace StudentGradeManagementSystem.Models;

public class Student
{
    public int Id { get; set; }

    public string StudentNumber { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Programme { get; set; } = string.Empty;

    public int Semester { get; set; }

    public bool IsActive { get; set; } = true;
    
    // Stores the path of the student's profile picture.
    public string? ProfilePicturePath { get; set; }
}