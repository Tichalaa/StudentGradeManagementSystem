
using Microsoft.EntityFrameworkCore;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Models;

namespace StudentGradeManagementSystem.Services;

public class GradeService
{
    private readonly AppDbContext _context;

    public GradeService(AppDbContext context)
    {
        _context = context;
    }

    // Get all assessments belonging to a subject.
    public async Task<List<StudentGradeManagementSystem.Models.Assessment>> GetAssessmentsForSubjectAsync(int subjectId)    {
        return await _context.Assessments
            .Where(a => a.SubjectId == subjectId)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    // Get all marks recorded for a student in a subject.
    public async Task<List<StudentAssessmentMark>> GetMarksForStudentAndSubjectAsync(
        int studentId, int subjectId)
    {
        return await _context.StudentAssessmentMarks
            .Include(m => m.Assessment)
            .Where(m =>
                m.StudentId == studentId &&
                m.Assessment != null &&
                m.Assessment.SubjectId == subjectId)
            .ToListAsync();
    }

    // Save new marks or update existing marks.
    public async Task SaveMarkAsync(
        int studentId, int assessmentId, decimal marksObtained)
    {
        var assessment = await _context.Assessments
            .FirstOrDefaultAsync(a => a.Id == assessmentId);

        if (assessment == null)
        {
            throw new Exception("Assessment not found.");
        }

        if (marksObtained < 0 || marksObtained > assessment.MaxMarks)
        {
            throw new Exception(
                $"Marks must be between 0 and {assessment.MaxMarks}.");
        }

        var studentExists = await _context.Students
            .AnyAsync(s => s.Id == studentId);

        if (!studentExists)
        {
            throw new Exception("Student not found.");
        }

        var existingMark = await _context.StudentAssessmentMarks
            .FirstOrDefaultAsync(m =>
                m.StudentId == studentId &&
                m.AssessmentId == assessmentId);

        if (existingMark == null)
        {
            var newMark = new StudentAssessmentMark
            {
                StudentId = studentId,
                AssessmentId = assessmentId,
                MarksObtained = marksObtained
            };

            _context.StudentAssessmentMarks.Add(newMark);
        }
        else
        {
            existingMark.MarksObtained = marksObtained;
        }

        await _context.SaveChangesAsync();
    }
}
