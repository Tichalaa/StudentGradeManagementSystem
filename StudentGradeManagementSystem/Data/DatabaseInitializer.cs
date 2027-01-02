
using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagementSystem.Data;

public class DatabaseInitializer
{
    private readonly AppDbContext _context;

    public DatabaseInitializer(AppDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync()
    {
        // Create the database if it does not exist.
        await _context.Database.EnsureCreatedAsync();

        // Add the profile picture column if it does not already exist.
        await _context.Database.OpenConnectionAsync();

        try
        {
            var connection = _context.Database.GetDbConnection();

            await using var command = connection.CreateCommand();

            command.CommandText =
                "SELECT COUNT(*) FROM pragma_table_info('Students') " +
                "WHERE name = 'ProfilePicturePath';";

            var result = await command.ExecuteScalarAsync();

            if (Convert.ToInt32(result) == 0)
            {
                command.CommandText =
                    "ALTER TABLE Students ADD COLUMN ProfilePicturePath TEXT NULL;";

                await command.ExecuteNonQueryAsync();
            }
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }

        // Create the marks table without deleting existing records.
        await _context.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS StudentAssessmentMarks
            (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                StudentId INTEGER NOT NULL,
                AssessmentId INTEGER NOT NULL,
                MarksObtained TEXT NOT NULL,

                FOREIGN KEY (StudentId)
                    REFERENCES Students (Id)
                    ON DELETE CASCADE,

                FOREIGN KEY (AssessmentId)
                    REFERENCES Assessments (Id)
                    ON DELETE RESTRICT
            );
        ");

        // Prevent duplicate marks for the same student and assessment.
        await _context.Database.ExecuteSqlRawAsync(@"
            CREATE UNIQUE INDEX IF NOT EXISTS
            IX_StudentAssessmentMarks_StudentId_AssessmentId
            ON StudentAssessmentMarks (StudentId, AssessmentId);
        ");
    }
}
