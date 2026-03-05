using EdTechPlatform.Api.Domain.DTOs;
using EdTechPlatform.Api.Domain.Entities;
using EdTechPlatform.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EdTechPlatform.Api.Services;

public class LessonService
{
    private readonly AppDbContext _db;
    private readonly NotificationService _notifications;

    public LessonService(AppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<IList<LessonDto>> GetByCourseAsync(Guid courseId)
    {
        return await _db.Lessons
            .Where(l => l.CourseId == courseId)
            .Include(l => l.Tests)
            .OrderBy(l => l.OrderIndex)
            .Select(l => new LessonDto(l.Id, l.Title, l.Content, l.VideoUrl,
                l.HomeworkDescription, l.OrderIndex, l.Tests.Count))
            .ToListAsync();
    }

    public async Task<LessonDto?> GetByIdAsync(Guid id)
    {
        var l = await _db.Lessons.Include(l => l.Tests).FirstOrDefaultAsync(l => l.Id == id);
        if (l == null) return null;
        return new LessonDto(l.Id, l.Title, l.Content, l.VideoUrl, l.HomeworkDescription, l.OrderIndex, l.Tests.Count);
    }

    public async Task<LessonDto> CreateAsync(Guid courseId, CreateLessonRequest req)
    {
        var lesson = new Lesson
        {
            CourseId = courseId,
            Title = req.Title,
            Content = req.Content,
            VideoUrl = req.VideoUrl,
            HomeworkDescription = req.HomeworkDescription,
            OrderIndex = req.OrderIndex
        };
        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync();

        // Уведомляем всех студентов, записанных на курс
        var enrolledUserIds = await _db.Enrollments
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            .Select(e => e.UserId)
            .ToListAsync();

        foreach (var userId in enrolledUserIds)
        {
            await _notifications.CreateAsync(userId, NotificationType.NewLesson,
                "Новый урок!", $"В курсе добавлен урок: {lesson.Title}");
        }

        return new LessonDto(lesson.Id, lesson.Title, lesson.Content,
            lesson.VideoUrl, lesson.HomeworkDescription, lesson.OrderIndex, 0);
    }

    public async Task<bool> DeleteAsync(Guid lessonId)
    {
        var lesson = await _db.Lessons.FindAsync(lessonId);
        if (lesson == null) return false;
        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
        return true;
    }
}

public class TestService
{
    private readonly AppDbContext _db;

    public TestService(AppDbContext db) => _db = db;

    public async Task<Test?> CreateAsync(Guid lessonId, CreateTestRequest req)
    {
        var test = new Test
        {
            LessonId = lessonId,
            Title = req.Title,
            PassingScore = req.PassingScore,
            TimeLimitMinutes = req.TimeLimitMinutes,
            MaxAttempts = req.MaxAttempts,
            Questions = req.Questions.Select(q => new Question
            {
                Text = q.Text,
                Difficulty = q.Difficulty,
                Options = q.Options.Select(o => new AnswerOption
                {
                    Text = o.Text,
                    IsCorrect = o.IsCorrect
                }).ToList()
            }).ToList()
        };
        _db.Tests.Add(test);
        await _db.SaveChangesAsync();
        return test;
    }

    public async Task<TestResultDto?> SubmitAsync(Guid userId, SubmitTestRequest req)
    {
        var test = await _db.Tests
            .Include(t => t.Questions).ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(t => t.Id == req.TestId);

        if (test == null) return null;

        int correct = 0;
        foreach (var answer in req.Answers)
        {
            var question = test.Questions.FirstOrDefault(q => q.Id == answer.QuestionId);
            if (question == null) continue;
            var option = question.Options.FirstOrDefault(o => o.Id == answer.SelectedOptionId);
            if (option?.IsCorrect == true) correct++;
        }

        int total = test.Questions.Count;
        int score = total > 0 ? (int)Math.Round((double)correct / total * 100) : 0;
        bool passed = score >= test.PassingScore;

        // Обновить прогресс по уроку
        var progress = await _db.Progresses.FirstOrDefaultAsync(p =>
            p.UserId == userId && p.LessonId == test.LessonId);
        if (progress != null)
        {
            progress.TestScore = score;
            progress.TestAttempts++;
            if (passed) progress.IsCompleted = true;
            await _db.SaveChangesAsync();
        }

        return new TestResultDto(req.TestId, score, passed, correct, total);
    }
}

public class EnrollmentService
{
    private readonly AppDbContext _db;
    private readonly NotificationService _notifications;

    public EnrollmentService(AppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<Enrollment?> EnrollAsync(Guid userId, EnrollRequest req)
    {
        var exists = await _db.Enrollments.AnyAsync(e =>
            e.UserId == userId && e.CourseId == req.CourseId);
        if (exists) return null;

        var enrollment = new Enrollment
        {
            UserId = userId,
            CourseId = req.CourseId,
            PricingTier = req.PricingTier
        };
        _db.Enrollments.Add(enrollment);

        // Создаём записи прогресса для каждого урока
        var lessons = await _db.Lessons.Where(l => l.CourseId == req.CourseId).ToListAsync();
        foreach (var lesson in lessons)
        {
            _db.Progresses.Add(new Progress
            {
                UserId = userId,
                CourseId = req.CourseId,
                LessonId = lesson.Id
            });
        }

        await _db.SaveChangesAsync();

        var course = await _db.Courses.FindAsync(req.CourseId);
        await _notifications.CreateAsync(userId, NotificationType.EnrollmentConfirmed,
            "Запись подтверждена!", $"Вы успешно записаны на курс: {course?.Title}");

        return enrollment;
    }

    public async Task<IList<Enrollment>> GetUserEnrollmentsAsync(Guid userId)
    {
        return await _db.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .ToListAsync();
    }
}

public class ProgressService
{
    private readonly AppDbContext _db;
    private readonly NotificationService _notifications;

    public ProgressService(AppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<IList<ProgressDto>> GetCourseProgressAsync(Guid userId, Guid courseId)
    {
        return await _db.Progresses
            .Include(p => p.Lesson)
            .Where(p => p.UserId == userId && p.CourseId == courseId)
            .Select(p => new ProgressDto(
                p.LessonId,
                p.Lesson!.Title,
                p.IsCompleted,
                p.TestScore,
                p.LastAccessedAt
            ))
            .ToListAsync();
    }

    public async Task<Progress?> UpdateProgressAsync(Guid userId, Guid courseId, UpdateProgressRequest req)
    {
        var progress = await _db.Progresses.FirstOrDefaultAsync(p =>
            p.UserId == userId && p.CourseId == courseId && p.LessonId == req.LessonId);

        if (progress == null)
        {
            progress = new Progress { UserId = userId, CourseId = courseId, LessonId = req.LessonId };
            _db.Progresses.Add(progress);
        }

        progress.IsCompleted = req.IsCompleted;
        progress.LastAccessedAt = DateTime.UtcNow;
        if (req.IsCompleted && progress.CompletedAt == null)
            progress.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        // Проверяем, завершён ли весь курс
        var allProgress = await _db.Progresses
            .Where(p => p.UserId == userId && p.CourseId == courseId)
            .ToListAsync();

        if (allProgress.All(p => p.IsCompleted) && allProgress.Count > 0)
        {
            var enrollment = await _db.Enrollments.FirstOrDefaultAsync(e =>
                e.UserId == userId && e.CourseId == courseId);
            if (enrollment != null && enrollment.Status != EnrollmentStatus.Completed)
            {
                enrollment.Status = EnrollmentStatus.Completed;
                enrollment.CompletedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();

                var course = await _db.Courses.FindAsync(courseId);
                await _notifications.CreateAsync(userId, NotificationType.CourseCompleted,
                    "Курс пройден!", $"Вы успешно завершили курс: {course?.Title}. Поздравляем!");
            }
        }

        return progress;
    }
}

public class NotificationService
{
    private readonly AppDbContext _db;

    public NotificationService(AppDbContext db) => _db = db;

    public async Task<Notification> CreateAsync(Guid userId, NotificationType type, string title, string message)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Message = message
        };
        _db.Notifications.Add(notification);
        await _db.SaveChangesAsync();
        return notification;
    }

    public async Task<IList<NotificationDto>> GetUserNotificationsAsync(Guid userId)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(n.Id, n.Type.ToString(), n.Title, n.Message, n.IsRead, n.CreatedAt))
            .ToListAsync();
    }

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);
        if (n != null) { n.IsRead = true; await _db.SaveChangesAsync(); }
    }
}
