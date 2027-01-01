using Microsoft.EntityFrameworkCore;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class AssessmentService
{
    private readonly AppDbContext _context;

    public AssessmentService(AppDbContext context)
    {
        _context = context;
    }

    // Get all assessments with their subject details
    public async Task<List<Assessment>> GetAllAssessmentsAsync()
    {
        return await _context.Assessments
            .Include(a => a.Subject)
            .AsNoTracking()
            .OrderBy(a => a.Subject!.SubjectName)
            .ToListAsync();
    }

    // Add a new assessment
    public async Task AddAssessmentAsync(Assessment assessment)
    {
        _context.Assessments.Add(assessment);
        await _context.SaveChangesAsync();
    }

    // Update an existing assessment
    public async Task UpdateAssessmentAsync(Assessment assessment)
    {
        var existingAssessment =
            await _context.Assessments.FindAsync(assessment.Id);

        if (existingAssessment == null)
        {
            throw new Exception("Assessment record not found.");
        }

        existingAssessment.SubjectId = assessment.SubjectId;
        existingAssessment.AssessmentName = assessment.AssessmentName;
        existingAssessment.MaxMarks = assessment.MaxMarks;
        existingAssessment.Weighting = assessment.Weighting;

        await _context.SaveChangesAsync();
    }

    // Delete an assessment
    public async Task DeleteAssessmentAsync(int id)
    {
        var assessment = await _context.Assessments.FindAsync(id);

        if (assessment != null)
        {
            _context.Assessments.Remove(assessment);
            await _context.SaveChangesAsync();
        }
    }
}