using Microsoft.EntityFrameworkCore;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class SubjectService
{
    private readonly AppDbContext _context;

    public SubjectService(AppDbContext context)
    {
        _context = context;
    }

    // Get all subjects
    public async Task<List<Subject>> GetAllSubjectsAsync()
    {
        return await _context.Subjects
            .AsNoTracking()
            .OrderBy(s => s.SubjectName)
            .ToListAsync();
    }

    // Add a new subject
    public async Task AddSubjectAsync(Subject subject)
    {
        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();
    }

    // Update an existing subject
    public async Task UpdateSubjectAsync(Subject subject)
    {
        var existingSubject = await _context.Subjects
            .FindAsync(subject.Id);

        if (existingSubject == null)
        {
            throw new Exception("Subject record not found.");
        }

        existingSubject.SubjectCode = subject.SubjectCode;
        existingSubject.SubjectName = subject.SubjectName;
        existingSubject.CreditHours = subject.CreditHours;

        await _context.SaveChangesAsync();
    }

    // Delete a subject
    public async Task DeleteSubjectAsync(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);

        if (subject != null)
        {
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
        }
    }

    // Check whether a subject code already exists
    public async Task<bool> SubjectCodeExistsAsync(
        string subjectCode, int? excludeId = null)
    {
        return await _context.Subjects.AnyAsync(s =>
            s.SubjectCode == subjectCode &&
            (!excludeId.HasValue || s.Id != excludeId.Value));
    }
}