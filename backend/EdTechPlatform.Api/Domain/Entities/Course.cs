namespace EdTechPlatform.Api.Domain.Entities;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid TeacherId { get; set; }
    public User? Teacher { get; set; }
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<string> Tags { get; set; } = new List<string>();
    public bool IsPublished { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class Lesson
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;  // текст или ссылка на видео
    public string? VideoUrl { get; set; }
    public string? HomeworkDescription { get; set; }
    public int OrderIndex { get; set; }
    public ICollection<Test> Tests { get; set; } = new List<Test>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Test
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public string Title { get; set; } = string.Empty;
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public int PassingScore { get; set; } = 70;  // процент правильных ответов
    public int? TimeLimitMinutes { get; set; }
    public int MaxAttempts { get; set; } = 3;
}

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TestId { get; set; }
    public string Text { get; set; } = string.Empty;
    public ICollection<AnswerOption> Options { get; set; } = new List<AnswerOption>();
    public string Difficulty { get; set; } = "medium"; // easy, medium, hard
}

public class AnswerOption
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}
