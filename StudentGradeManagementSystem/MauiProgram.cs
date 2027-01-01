using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using StudentGradeManagementSystem.Data;
using StudentGradeManagementSystem.Services;

namespace StudentGradeManagementSystem;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

        // SQLite database location
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "StudentGradeManagement.db3");

        // Configure Entity Framework Core
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));
        builder.Services.AddScoped<DatabaseInitializer>();
        builder.Services.AddScoped<StudentService>();
        builder.Services.AddScoped<SubjectService>();
        builder.Services.AddScoped<AssessmentService>();
        builder.Services.AddScoped<GradeService>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}