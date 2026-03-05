namespace EdTechPlatform.Api.Patterns.Builder;

/// <summary>
/// Учебный план курса — сложный объект, который строится через Builder.
/// </summary>
public class CoursePlan
{
    public string PlanName { get; set; } = string.Empty;
    public string PlanType { get; set; } = string.Empty;
    public List<PlanLesson> Lessons { get; set; } = new();
    public List<PlanSection> Sections { get; set; } = new();
    public List<PlanTest> Tests { get; set; } = new();
    public int PassingScore { get; set; } = 70;
    public int MaxAttempts { get; set; } = 3;
    public TimeSpan? TimeLimit { get; set; }
    public string Description => $"{PlanName} ({PlanType}): " +
        $"{Lessons.Count} уроков, {Tests.Count} тестов, " +
        $"порог прохождения: {PassingScore}%";
}

public record PlanLesson(string Title, string Difficulty, int DurationMinutes);
public record PlanSection(string Title, IList<string> LessonTitles);
public record PlanTest(string Title, string Difficulty, int QuestionCount);

/// <summary>
/// ПАТТЕРН: BUILDER — Интерфейс строителя учебного плана.
/// Определяет шаги построения сложного объекта CoursePlan.
/// </summary>
public interface ICoursePlanBuilder
{
    ICoursePlanBuilder SetPlanName(string name);
    ICoursePlanBuilder AddLesson(string title, string difficulty = "easy", int durationMinutes = 30);
    ICoursePlanBuilder AddSection(string title, IList<string> lessonTitles);
    ICoursePlanBuilder AddTest(string title, string difficulty = "medium", int questionCount = 10);
    ICoursePlanBuilder SetPassingScore(int score);
    ICoursePlanBuilder SetTimeLimit(TimeSpan limit);
    ICoursePlanBuilder SetMaxAttempts(int attempts);
    CoursePlan Build();
}

/// <summary>
/// ПАТТЕРН: BUILDER — Конкретный строитель для плана курса начального уровня.
/// Собирает простой план: немного уроков, лёгкие тесты.
/// </summary>
public class BeginnerCoursePlanBuilder : ICoursePlanBuilder
{
    private CoursePlan _plan = new() { PlanType = "Beginner" };

    public ICoursePlanBuilder SetPlanName(string name)
    {
        _plan.PlanName = name;
        return this;
    }

    public ICoursePlanBuilder AddLesson(string title, string difficulty = "easy", int durationMinutes = 30)
    {
        _plan.Lessons.Add(new PlanLesson(title, difficulty, durationMinutes));
        return this;
    }

    public ICoursePlanBuilder AddSection(string title, IList<string> lessonTitles)
    {
        _plan.Sections.Add(new PlanSection(title, lessonTitles));
        return this;
    }

    public ICoursePlanBuilder AddTest(string title, string difficulty = "easy", int questionCount = 5)
    {
        _plan.Tests.Add(new PlanTest(title, difficulty, questionCount));
        return this;
    }

    public ICoursePlanBuilder SetPassingScore(int score)
    {
        _plan.PassingScore = score;
        return this;
    }

    public ICoursePlanBuilder SetTimeLimit(TimeSpan limit)
    {
        _plan.TimeLimit = limit;
        return this;
    }

    public ICoursePlanBuilder SetMaxAttempts(int attempts)
    {
        _plan.MaxAttempts = attempts;
        return this;
    }

    public CoursePlan Build()
    {
        var result = _plan;
        // Сброс для повторного использования строителя
        _plan = new CoursePlan { PlanType = "Beginner" };
        return result;
    }
}

/// <summary>
/// ПАТТЕРН: BUILDER — Конкретный строитель для интенсивного учебного плана.
/// Больше уроков, сложные тесты, строгий дедлайн.
/// </summary>
public class IntensiveCoursePlanBuilder : ICoursePlanBuilder
{
    private CoursePlan _plan = new() { PlanType = "Intensive" };

    public ICoursePlanBuilder SetPlanName(string name)
    {
        _plan.PlanName = name;
        return this;
    }

    public ICoursePlanBuilder AddLesson(string title, string difficulty = "hard", int durationMinutes = 60)
    {
        _plan.Lessons.Add(new PlanLesson(title, difficulty, durationMinutes));
        return this;
    }

    public ICoursePlanBuilder AddSection(string title, IList<string> lessonTitles)
    {
        _plan.Sections.Add(new PlanSection(title, lessonTitles));
        return this;
    }

    public ICoursePlanBuilder AddTest(string title, string difficulty = "hard", int questionCount = 20)
    {
        _plan.Tests.Add(new PlanTest(title, difficulty, questionCount));
        return this;
    }

    public ICoursePlanBuilder SetPassingScore(int score)
    {
        _plan.PassingScore = score;
        return this;
    }

    public ICoursePlanBuilder SetTimeLimit(TimeSpan limit)
    {
        _plan.TimeLimit = limit;
        return this;
    }

    public ICoursePlanBuilder SetMaxAttempts(int attempts)
    {
        _plan.MaxAttempts = attempts;
        return this;
    }

    public CoursePlan Build()
    {
        var result = _plan;
        _plan = new CoursePlan { PlanType = "Intensive" };
        return result;
    }
}

/// <summary>
/// ПАТТЕРН: BUILDER + DIRECTOR
/// ============================
/// Director знает, в каком порядке вызывать методы строителя.
/// Он инкапсулирует рецепты построения конкретных конфигураций учебного плана.
/// Клиентский код (сервис/контроллер) не знает деталей — он просто вызывает
/// BuildBasicCoursePlan() или BuildIntensiveCoursePlan().
/// </summary>
public class CoursePlanDirector
{
    private ICoursePlanBuilder _builder;

    public CoursePlanDirector(ICoursePlanBuilder builder) => _builder = builder;

    public void SetBuilder(ICoursePlanBuilder builder) => _builder = builder;

    /// <summary>Строит базовый план для начинающих: мало уроков, простые тесты.</summary>
    public CoursePlan BuildBasicCoursePlan(string courseName)
    {
        return _builder
            .SetPlanName($"{courseName} — Базовый план")
            .AddSection("Введение", new[] { "Что такое программирование", "Установка среды" })
            .AddLesson("Что такое программирование", "easy", 20)
            .AddLesson("Установка среды разработки", "easy", 30)
            .AddLesson("Hello World", "easy", 25)
            .AddTest("Проверочный тест: Основы", "easy", 5)
            .SetPassingScore(60)
            .SetMaxAttempts(5)
            .Build();
    }

    /// <summary>Строит интенсивный план: много уроков, сложные тесты, лимит времени.</summary>
    public CoursePlan BuildIntensiveCoursePlan(string courseName)
    {
        return _builder
            .SetPlanName($"{courseName} — Интенсив")
            .AddSection("Основы", new[] { "Синтаксис", "Типы данных", "Управление потоком" })
            .AddSection("Продвинутые темы", new[] { "ООП", "Паттерны", "Тестирование" })
            .AddLesson("Синтаксис языка", "medium", 45)
            .AddLesson("Типы данных и переменные", "medium", 40)
            .AddLesson("Управление потоком", "medium", 50)
            .AddLesson("ООП: классы и объекты", "hard", 60)
            .AddLesson("Паттерны проектирования", "hard", 75)
            .AddLesson("Unit-тестирование", "hard", 60)
            .AddTest("Тест: Основы синтаксиса", "medium", 15)
            .AddTest("Финальный экзамен", "hard", 30)
            .SetPassingScore(80)
            .SetTimeLimit(TimeSpan.FromHours(2))
            .SetMaxAttempts(2)
            .Build();
    }

    /// <summary>Строит финальный экзаменационный план.</summary>
    public CoursePlan BuildFinalExamPlan(string courseName)
    {
        return _builder
            .SetPlanName($"{courseName} — Финальный экзамен")
            .AddTest("Часть 1: Теория", "hard", 25)
            .AddTest("Часть 2: Практические задачи", "hard", 20)
            .AddTest("Часть 3: Архитектура", "hard", 15)
            .SetPassingScore(85)
            .SetTimeLimit(TimeSpan.FromHours(3))
            .SetMaxAttempts(1)
            .Build();
    }
}
