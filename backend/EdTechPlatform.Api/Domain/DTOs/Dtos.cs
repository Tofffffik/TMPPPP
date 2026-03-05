namespace EdTechPlatform.Api.Domain.DTOs;

// ──── Auth ────────────────────────────────────────────────────────────────────
public record RegisterRequest(string Username, string Email, string Password, string Role = "Student");
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Username, string Role, Guid UserId);

// ──── Course ──────────────────────────────────────────────────────────────────
public record CreateCourseRequest(string Title, string Description, IList<string>? Tags);
public record UpdateCourseRequest(string? Title, string? Description, bool? IsPublished);

public record CourseDto(
    Guid Id,
    string Title,
    string Description,
    string TeacherUsername,
    IList<string> Tags,
    bool IsPublished,
    int LessonCount,
    DateTime CreatedAt
);

public record CourseDetailDto(
    Guid Id,
    string Title,
    string Description,
    string TeacherUsername,
    IList<string> Tags,
    bool IsPublished,
    IList<LessonDto> Lessons,
    DateTime CreatedAt
);

// Decorated course response (для демонстрации паттерна Decorator)
public record DecoratedCourseDto(
    Guid Id,
    string Title,
    string Description,
    bool HasCertificate,
    decimal Price,
    IList<string> Features,
    string Tier  // basic | premium | enterprise
);

// ──── Lesson ──────────────────────────────────────────────────────────────────
public record CreateLessonRequest(
    string Title,
    string Content,
    string? VideoUrl,
    string? HomeworkDescription,
    int OrderIndex
);

public record LessonDto(
    Guid Id,
    string Title,
    string Content,
    string? VideoUrl,
    string? HomeworkDescription,
    int OrderIndex,
    int TestCount
);

// ──── Test ────────────────────────────────────────────────────────────────────
public record CreateTestRequest(
    string Title,
    int PassingScore,
    int? TimeLimitMinutes,
    int MaxAttempts,
    IList<CreateQuestionRequest> Questions
);

public record CreateQuestionRequest(
    string Text,
    string Difficulty,
    IList<CreateAnswerOptionRequest> Options
);

public record CreateAnswerOptionRequest(string Text, bool IsCorrect);

public record SubmitTestRequest(Guid TestId, IList<SubmitAnswerRequest> Answers);
public record SubmitAnswerRequest(Guid QuestionId, Guid SelectedOptionId);
public record TestResultDto(Guid TestId, int Score, bool Passed, int CorrectCount, int TotalCount);

// ──── Enrollment ──────────────────────────────────────────────────────────────
public record EnrollRequest(Guid CourseId, string PricingTier = "basic");

// ──── Progress ────────────────────────────────────────────────────────────────
public record UpdateProgressRequest(Guid LessonId, bool IsCompleted);
public record ProgressDto(Guid LessonId, string LessonTitle, bool IsCompleted, int? TestScore, DateTime LastAccessedAt);

// ──── Notification ────────────────────────────────────────────────────────────
public record NotificationDto(Guid Id, string Type, string Title, string Message, bool IsRead, DateTime CreatedAt);

// ──── Session ─────────────────────────────────────────────────────────────────
public record SessionDto(Guid UserId, string Username, Guid? CurrentCourseId, Guid? CurrentLessonId, DateTime LastActivity);

// ──── CoursePlan (Builder) ────────────────────────────────────────────────────
public record BuildCoursePlanRequest(string PlanType, string CourseName);
