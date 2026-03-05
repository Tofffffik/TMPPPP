namespace EdTechPlatform.Api.Patterns.Singleton;

/// <summary>
/// Информация об активной сессии пользователя.
/// </summary>
public class UserSession
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid? CurrentCourseId { get; set; }
    public Guid? CurrentLessonId { get; set; }
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// ПАТТЕРН: SINGLETON
/// ==================
/// UserSessionManager хранит карту активных сессий пользователей в памяти.
/// Реализован как Singleton через DI-контейнер (AddSingleton):
/// - Гарантируется единственность экземпляра в рамках одного процесса.
/// - Все сервисы получают один и тот же экземпляр через внедрение зависимостей.
///
/// РИСКИ И ОГРАНИЧЕНИЯ:
/// - В распределённых системах (несколько инстансов приложения) данные будут
///   рассинхронизированы — каждый инстанс имеет свой экземпляр Singleton.
///   Решение: заменить на Redis/Distributed Cache.
/// - При перезапуске приложения сессии теряются.
/// - Необходима потокобезопасность: используется ConcurrentDictionary.
/// </summary>
public class UserSessionManager
{
    // ConcurrentDictionary обеспечивает потокобезопасность без явных локов
    private readonly System.Collections.Concurrent.ConcurrentDictionary<Guid, UserSession> _sessions = new();

    /// <summary>
    /// Создать (или обновить) сессию для вошедшего пользователя.
    /// </summary>
    public UserSession CreateSession(Guid userId, string username, string role)
    {
        var session = new UserSession
        {
            UserId = userId,
            Username = username,
            Role = role
        };
        _sessions[userId] = session;
        return session;
    }

    /// <summary>
    /// Получить текущую сессию пользователя (или null, если не залогинен).
    /// </summary>
    public UserSession? GetCurrentSession(Guid userId)
    {
        _sessions.TryGetValue(userId, out var session);
        if (session != null)
            session.LastActivity = DateTime.UtcNow;
        return session;
    }

    /// <summary>
    /// Обновить текущий курс в сессии пользователя.
    /// </summary>
    public void UpdateCurrentCourse(Guid userId, Guid courseId)
    {
        if (_sessions.TryGetValue(userId, out var session))
        {
            session.CurrentCourseId = courseId;
            session.LastActivity = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Обновить текущий урок в сессии пользователя.
    /// </summary>
    public void UpdateCurrentLesson(Guid userId, Guid lessonId)
    {
        if (_sessions.TryGetValue(userId, out var session))
        {
            session.CurrentLessonId = lessonId;
            session.LastActivity = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Завершить сессию (логаут).
    /// </summary>
    public void Logout(Guid userId)
    {
        _sessions.TryRemove(userId, out _);
    }

    /// <summary>
    /// Получить все активные сессии (для мониторинга / админки).
    /// </summary>
    public IEnumerable<UserSession> GetAllActiveSessions()
        => _sessions.Values.Where(s => s.LastActivity > DateTime.UtcNow.AddHours(-2));

    public int ActiveSessionCount => _sessions.Count;
}
