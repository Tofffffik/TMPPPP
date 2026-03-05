using EdTechPlatform.Api.Domain.DTOs;
using EdTechPlatform.Api.Domain.Entities;
using EdTechPlatform.Api.Infrastructure;
using EdTechPlatform.Api.Patterns.Decorator;
using Microsoft.EntityFrameworkCore;

namespace EdTechPlatform.Api.Services;

public class CourseService
{
    private readonly AppDbContext _db;

    public CourseService(AppDbContext db) => _db = db;

    public async Task<IList<CourseDto>> GetAllAsync()
    {
        return await _db.Courses
            .Include(c => c.Teacher)
            .Include(c => c.Lessons)
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<CourseDetailDto?> GetByIdAsync(Guid id)
    {
        var course = await _db.Courses
            .Include(c => c.Teacher)
            .Include(c => c.Lessons)
                .ThenInclude(l => l.Tests)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return null;

        return new CourseDetailDto(
            course.Id,
            course.Title,
            course.Description,
            course.Teacher?.Username ?? "Unknown",
            course.Tags.ToList(),
            course.IsPublished,
            course.Lessons.OrderBy(l => l.OrderIndex).Select(l => new LessonDto(
                l.Id, l.Title, l.Content, l.VideoUrl, l.HomeworkDescription,
                l.OrderIndex, l.Tests.Count)).ToList(),
            course.CreatedAt
        );
    }

    public async Task<CourseDto?> CreateAsync(Guid teacherId, CreateCourseRequest req)
    {
        var course = new Course
        {
            Title = req.Title,
            Description = req.Description,
            TeacherId = teacherId,
            Tags = req.Tags ?? new List<string>()
        };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        await _db.Entry(course).Reference(c => c.Teacher).LoadAsync();
        return MapToDto(course);
    }

    public async Task<CourseDto?> UpdateAsync(Guid courseId, Guid userId, UpdateCourseRequest req)
    {
        var course = await _db.Courses.Include(c => c.Teacher).FirstOrDefaultAsync(c => c.Id == courseId);
        if (course == null) return null;

        if (req.Title != null) course.Title = req.Title;
        if (req.Description != null) course.Description = req.Description;
        if (req.IsPublished.HasValue) course.IsPublished = req.IsPublished.Value;

        await _db.SaveChangesAsync();
        return MapToDto(course);
    }

    public async Task<bool> DeleteAsync(Guid courseId)
    {
        var course = await _db.Courses.FindAsync(courseId);
        if (course == null) return false;
        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// ПАТТЕРН: DECORATOR — применение декораторов в зависимости от тарифа.
    /// Базовый курс оборачивается нужными декораторами на основе PricingTier.
    /// Клиент (endpoint) получает расширенное описание без изменения BaseCourse.
    /// </summary>
    public async Task<DecoratedCourseDto?> GetDecoratedCourseAsync(Guid courseId, string pricingTier)
    {
        var course = await _db.Courses.FindAsync(courseId);
        if (course == null) return null;

        // Создаём базовый компонент
        ICourseContent content = new BaseCourse(course.Title, course.Description, 1000m);

        // Применяем декораторы в зависимости от тарифа
        content = pricingTier switch
        {
            "premium" =>
                // premium = сертификат
                new CertificateCourseDecorator(content),
            "enterprise" =>
                // enterprise = сертификат + доп. материалы (стековое оборачивание!)
                new ExtraMaterialsCourseDecorator(
                    new CertificateCourseDecorator(content)),
            _ =>
                // basic — без дополнений
                content
        };

        return new DecoratedCourseDto(
            course.Id,
            course.Title,
            content.GetDescription(),
            content.HasCertificate,
            content.GetPrice(),
            content.GetFeatures(),
            pricingTier
        );
    }

    private static CourseDto MapToDto(Course c) => new(
        c.Id, c.Title, c.Description,
        c.Teacher?.Username ?? "Unknown",
        c.Tags.ToList(), c.IsPublished, c.Lessons.Count, c.CreatedAt);
}
