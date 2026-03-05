using EdTechPlatform.Api.Domain.DTOs;
using EdTechPlatform.Api.Patterns.Builder;
using EdTechPlatform.Api.Patterns.Singleton;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EdTechPlatform.Api.Controllers;

/// <summary>
/// Демонстрационный контроллер паттернов: Singleton и Builder+Director.
/// </summary>
[ApiController]
[Route("api/patterns")]
public class PatternsController : ControllerBase
{
    private readonly UserSessionManager _sessionManager; // SINGLETON
    private readonly CoursePlanDirector _director;

    public PatternsController(UserSessionManager sessionManager)
    {
        _sessionManager = sessionManager;
        // Director будет создавать строителей на лету
        _director = new CoursePlanDirector(new BeginnerCoursePlanBuilder());
    }

    // ──────────────── SINGLETON ───────────────────────────────────────────────

    /// <summary>
    /// ПАТТЕРН: SINGLETON — получить текущую сессию пользователя.
    /// Сессия хранится в единственном экземпляре UserSessionManager.
    /// </summary>
    [HttpGet("session")]
    [Authorize]
    public IActionResult GetSession()
    {
        var userId = GetUserId();
        var session = _sessionManager.GetCurrentSession(userId);
        if (session == null) return NotFound(new { message = "Активная сессия не найдена." });
        return Ok(new SessionDto(session.UserId, session.Username,
            session.CurrentCourseId, session.CurrentLessonId, session.LastActivity));
    }

    /// <summary>Обновить текущий курс в сессии.</summary>
    [HttpPut("session/course/{courseId:guid}")]
    [Authorize]
    public IActionResult UpdateCourse(Guid courseId)
    {
        var userId = GetUserId();
        _sessionManager.UpdateCurrentCourse(userId, courseId);
        return NoContent();
    }

    /// <summary>Обновить текущий урок в сессии.</summary>
    [HttpPut("session/lesson/{lessonId:guid}")]
    [Authorize]
    public IActionResult UpdateLesson(Guid lessonId)
    {
        var userId = GetUserId();
        _sessionManager.UpdateCurrentLesson(userId, lessonId);
        return NoContent();
    }

    /// <summary>Выйти и удалить сессию из Singleton.</summary>
    [HttpDelete("session")]
    [Authorize]
    public IActionResult Logout()
    {
        var userId = GetUserId();
        _sessionManager.Logout(userId);
        return NoContent();
    }

    /// <summary>Мониторинг активных сессий (только Admin).</summary>
    [HttpGet("sessions/active")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetActiveSessions()
    {
        var sessions = _sessionManager.GetAllActiveSessions();
        return Ok(new
        {
            Count = _sessionManager.ActiveSessionCount,
            Sessions = sessions.Select(s => new SessionDto(
                s.UserId, s.Username, s.CurrentCourseId, s.CurrentLessonId, s.LastActivity))
        });
    }

    // ──────────────── BUILDER + DIRECTOR ─────────────────────────────────────

    /// <summary>
    /// ПАТТЕРН: BUILDER + DIRECTOR — построить учебный план по типу.
    /// Director использует нужный Builder для пошаговой сборки CoursePlan.
    /// planType: basic | intensive | exam
    /// </summary>
    [HttpPost("course-plan")]
    public IActionResult BuildCoursePlan([FromBody] BuildCoursePlanRequest req)
    {
        CoursePlan plan = req.PlanType.ToLower() switch
        {
            "intensive" =>
                // Director + IntensiveCoursePlanBuilder
                BuildWith(new IntensiveCoursePlanBuilder(), d => d.BuildIntensiveCoursePlan(req.CourseName)),
            "exam" =>
                // Director + IntensiveCoursePlanBuilder (сложный экзамен)
                BuildWith(new IntensiveCoursePlanBuilder(), d => d.BuildFinalExamPlan(req.CourseName)),
            _ =>
                // Director + BeginnerCoursePlanBuilder (по умолчанию)
                BuildWith(new BeginnerCoursePlanBuilder(), d => d.BuildBasicCoursePlan(req.CourseName))
        };

        return Ok(new
        {
            plan.PlanName,
            plan.PlanType,
            plan.Description,
            plan.PassingScore,
            plan.MaxAttempts,
            TimeLimit = plan.TimeLimit?.ToString(),
            Sections = plan.Sections,
            Lessons = plan.Lessons,
            Tests = plan.Tests
        });
    }

    // Хелпер: устанавливает строителя в Director и строит план
    private CoursePlan BuildWith(ICoursePlanBuilder builder, Func<CoursePlanDirector, CoursePlan> build)
    {
        _director.SetBuilder(builder);
        return build(_director);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
