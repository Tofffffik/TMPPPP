namespace EdTechPlatform.Api.Patterns.Decorator;

/// <summary>
/// ПАТТЕРН: DECORATOR — Базовая реализация (Concrete Component)
/// Базовый курс без дополнительных опций.
/// </summary>
public class BaseCourse : ICourseContent
{
    private readonly string _title;
    private readonly string _description;
    private readonly decimal _price;

    public BaseCourse(string title, string description, decimal price = 0m)
    {
        _title = title;
        _description = description;
        _price = price;
    }

    public string GetDescription() => $"{_title}: {_description}";

    public IList<string> GetFeatures() => new List<string>
    {
        "Доступ к урокам",
        "Поддержка в чате",
        "Трекинг прогресса"
    };

    public bool HasCertificate => false;

    public decimal GetPrice() => _price;
}

/// <summary>
/// ПАТТЕРН: DECORATOR — Абстрактный декоратор.
/// Хранит ссылку на оборачиваемый компонент и делегирует ему вызовы.
/// </summary>
public abstract class CourseDecorator : ICourseContent
{
    protected readonly ICourseContent _inner;

    protected CourseDecorator(ICourseContent inner) => _inner = inner;

    public virtual string GetDescription() => _inner.GetDescription();
    public virtual IList<string> GetFeatures() => _inner.GetFeatures();
    public virtual bool HasCertificate => _inner.HasCertificate;
    public virtual decimal GetPrice() => _inner.GetPrice();
}

/// <summary>
/// ПАТТЕРН: DECORATOR — Конкретный декоратор: добавляет сертификацию.
/// При вызове GetFeatures() добавляет строку про сертификат сверх базового списка.
/// </summary>
public class CertificateCourseDecorator : CourseDecorator
{
    private readonly string _certAuthority;

    public CertificateCourseDecorator(ICourseContent inner, string certAuthority = "EdTech Academy")
        : base(inner)
    {
        _certAuthority = certAuthority;
    }

    public override string GetDescription()
        => _inner.GetDescription() + $" [Сертификат: {_certAuthority}]";

    public override IList<string> GetFeatures()
    {
        var features = _inner.GetFeatures().ToList();
        features.Add($"Именной сертификат от {_certAuthority}");
        features.Add("Верификация сертификата по QR-коду");
        return features;
    }

    // Переопределяем: этот декоратор добавляет сертификат
    public override bool HasCertificate => true;

    public override decimal GetPrice() => _inner.GetPrice() + 500m;
}

/// <summary>
/// ПАТТЕРН: DECORATOR — Конкретный декоратор: добавляет дополнительные материалы.
/// PDF, чек-листы, домашние задания — всё добавляется поверх базового курса.
/// </summary>
public class ExtraMaterialsCourseDecorator : CourseDecorator
{
    private readonly IList<string> _materials;

    public ExtraMaterialsCourseDecorator(
        ICourseContent inner,
        IList<string>? materials = null)
        : base(inner)
    {
        _materials = materials ?? new List<string> { "PDF-конспекты", "Чек-листы", "Задания для практики" };
    }

    public override string GetDescription()
        => _inner.GetDescription() + " [+Доп. материалы]";

    public override IList<string> GetFeatures()
    {
        var features = _inner.GetFeatures().ToList();
        foreach (var mat in _materials)
            features.Add($"Материал: {mat}");
        return features;
    }

    public override decimal GetPrice() => _inner.GetPrice() + 300m;
}
