using Microsoft.EntityFrameworkCore;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class StudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    // Get all students
    public async Task<List<Student>> GetAllStudentsAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.FullName)
            .ToListAsync();
    }

    // Add a new student
    public async Task AddStudentAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
    }

    // Update an existing student
    public async Task UpdateStudentAsync(Student student)
    {
        // Find the existing student in the database
        var existingStudent = await _context.Students.FindAsync(student.Id);

        if (existingStudent == null)
        {
            throw new Exception("Student record not found.");
        }

        // Update the student's details
        existingStudent.StudentNumber = student.StudentNumber;
        existingStudent.FullName = student.FullName;
        existingStudent.Email = student.Email;
        existingStudent.Programme = student.Programme;
        existingStudent.Semester = student.Semester;
        existingStudent.IsActive = student.IsActive;

        // Save the changes
        await _context.SaveChangesAsync();
    }

    // Delete a student
    public async Task DeleteStudentAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }

    // Check whether a student number already exists
    public async Task<bool> StudentNumberExistsAsync(
        string studentNumber, int? excludeId = null)
    {
        return await _context.Students.AnyAsync(s =>
            s.StudentNumber == studentNumber &&
            (!excludeId.HasValue || s.Id != excludeId.Value));
    }
}