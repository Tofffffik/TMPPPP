using EdTechPlatform.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EdTechPlatform.Api.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Test> Tests => Set<Test>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Progress> Progresses => Set<Progress>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed data для демонстрации
        var teacherId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var studentId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var courseId1 = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var courseId2 = Guid.Parse("44444444-4444-4444-4444-444444444444");

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = teacherId,
                Username = "teacher_john",
                Email = "john@edtech.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Teacher123!"),
                Role = UserRole.Teacher
            },
            new User
            {
                Id = studentId,
                Username = "student_alice",
                Email = "alice@edtech.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                Role = UserRole.Student
            }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = courseId1,
                Title = "C# для начинающих",
                Description = "Полный курс по C# с нуля до уровня Junior",
                TeacherId = teacherId,
                IsPublished = true,
                Tags = new List<string> { "csharp", "beginner", "dotnet" }
            },
            new Course
            {
                Id = courseId2,
                Title = "ASP.NET Core Web API",
                Description = "Разработка REST API на ASP.NET Core 8",
                TeacherId = teacherId,
                IsPublished = true,
                Tags = new List<string> { "aspnet", "webapi", "dotnet" }
            }
        );

        // Ignore Tags as a collection — use owned or convert
        modelBuilder.Entity<Course>()
            .Property(c => c.Tags)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            );
    }
}
