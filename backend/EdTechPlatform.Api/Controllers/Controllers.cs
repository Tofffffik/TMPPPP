using System.Security.Claims;
using EdTechPlatform.Api.Domain.DTOs;
using EdTechPlatform.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EdTechPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly CourseService _courseService;
    public CoursesController(CourseService courseService) => _courseService = courseService;

    /// <summary>Список всех опубликованных курсов.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _courseService.GetAllAsync());

    /// <summary>Детали курса с уроками.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var course = await _courseService.GetByIdAsync(id);
        return course == null ? NotFound() : Ok(course);
    }

    /// <summary>
    /// ПАТТЕРН: DECORATOR — endpoint демонстрации.
    /// Возвращает курс с применёнными декораторами согласно выбранному тарифу.
    /// tier: basic | premium | enterprise
    /// </summary>
    [HttpGet("{id:guid}/decorated")]
    public async Task<IActionResult> GetDecorated(Guid id, [FromQuery] string tier = "basic")
    {
        var result = await _courseService.GetDecoratedCourseAsync(id, tier);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>Создать курс (только Teacher/Admin).</summary>
    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCourseRequest req)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();
        var course = await _courseService.CreateAsync(userId, req);
        return CreatedAtAction(nameof(GetById), new { id = course!.Id }, course);
    }

    /// <summary>Обновить курс.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseRequest req)
    {
        var userId = GetUserId();
        var course = await _courseService.UpdateAsync(id, userId, req);
        return course == null ? NotFound() : Ok(course);
    }

    /// <summary>Удалить курс.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _courseService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}

[ApiController]
[Route("api/courses/{courseId:guid}/lessons")]
public class LessonsController : ControllerBase
{
    private readonly LessonService _lessonService;
    private readonly TestService _testService;

    public LessonsController(LessonService lessonService, TestService testService)
    {
        _lessonService = lessonService;
        _testService = testService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid courseId)
        => Ok(await _lessonService.GetByCourseAsync(courseId));

    [HttpGet("{lessonId:guid}")]
    public async Task<IActionResult> GetById(Guid courseId, Guid lessonId)
    {
        var lesson = await _lessonService.GetByIdAsync(lessonId);
        return lesson == null ? NotFound() : Ok(lesson);
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateLessonRequest req)
    {
        var lesson = await _lessonService.CreateAsync(courseId, req);
        return CreatedAtAction(nameof(GetById), new { courseId, lessonId = lesson.Id }, lesson);
    }

    [HttpDelete("{lessonId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Delete(Guid courseId, Guid lessonId)
    {
        var deleted = await _lessonService.DeleteAsync(lessonId);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{lessonId:guid}/tests")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> CreateTest(Guid courseId, Guid lessonId, [FromBody] CreateTestRequest req)
    {
        var test = await _testService.CreateAsync(lessonId, req);
        return Ok(test);
    }
}

[ApiController]
[Route("api/tests")]
public class TestsController : ControllerBase
{
    private readonly TestService _testService;
    public TestsController(TestService testService) => _testService = testService;

    /// <summary>Отправить ответы на тест и получить результат.</summary>
    [HttpPost("submit")]
    [Authorize]
    public async Task<IActionResult> Submit([FromBody] SubmitTestRequest req)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();
        var result = await _testService.SubmitAsync(userId, req);
        return result == null ? NotFound() : Ok(result);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly EnrollmentService _enrollmentService;
    public EnrollmentsController(EnrollmentService enrollmentService) => _enrollmentService = enrollmentService;

    /// <summary>Записаться на курс.</summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Enroll([FromBody] EnrollRequest req)
    {
        var userId = GetUserId();
        if (userId == Guid.Empty) return Unauthorized();
        var enrollment = await _enrollmentService.EnrollAsync(userId, req);
        if (enrollment == null) return Conflict(new { error = "Вы уже записаны на этот курс." });
        return Ok(enrollment);
    }

    /// <summary>Список курсов, на которые записан студент.</summary>
    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMy()
    {
        var userId = GetUserId();
        var enrollments = await _enrollmentService.GetUserEnrollmentsAsync(userId);
        return Ok(enrollments);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}

[ApiController]
[Route("api/progress")]
public class ProgressController : ControllerBase
{
    private readonly ProgressService _progressService;
    public ProgressController(ProgressService progressService) => _progressService = progressService;

    [HttpGet("{courseId:guid}")]
    [Authorize]
    public async Task<IActionResult> Get(Guid courseId)
    {
        var userId = GetUserId();
        var progress = await _progressService.GetCourseProgressAsync(userId, courseId);
        return Ok(progress);
    }

    [HttpPut("{courseId:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid courseId, [FromBody] UpdateProgressRequest req)
    {
        var userId = GetUserId();
        var progress = await _progressService.UpdateProgressAsync(userId, courseId, req);
        return progress == null ? NotFound() : Ok(progress);
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}

[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;
    public NotificationsController(NotificationService notificationService) => _notificationService = notificationService;

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get()
    {
        var userId = GetUserId();
        return Ok(await _notificationService.GetUserNotificationsAsync(userId));
    }

    [HttpPut("{id:guid}/read")]
    [Authorize]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var userId = GetUserId();
        await _notificationService.MarkAsReadAsync(id, userId);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
