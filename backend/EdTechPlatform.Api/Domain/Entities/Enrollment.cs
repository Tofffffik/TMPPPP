namespace EdTechPlatform.Api.Domain.Entities;

public enum EnrollmentStatus { Active, Completed, Dropped }

public class Enrollment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string PricingTier { get; set; } = "basic"; // basic, premium, enterprise
}

public class Progress
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }
    public Guid LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedAt { get; set; }
    public int? TestScore { get; set; }
    public int TestAttempts { get; set; } = 0;
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
}

public enum NotificationType { NewLesson, Deadline, CourseCompleted, EnrollmentConfirmed, TestResult }

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
