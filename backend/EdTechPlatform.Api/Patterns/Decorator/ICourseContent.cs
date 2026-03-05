namespace EdTechPlatform.Api.Patterns.Decorator;

/// <summary>
/// ПАТТЕРН: DECORATOR
/// ==================
/// Интерфейс ICourseContent определяет контракт курса, который можно динамически
/// расширять декораторами без изменения базового класса.
/// Это позволяет комбинировать функциональность (сертификат + материалы)
/// без создания множества подклассов.
/// </summary>
public interface ICourseContent
{
    /// <summary>Возвращает описание курса с учётом всех применённых декораторов.</summary>
    string GetDescription();

    /// <summary>Возвращает список функций/возможностей курса.</summary>
    IList<string> GetFeatures();

    /// <summary>Возвращает признак наличия сертификата.</summary>
    bool HasCertificate { get; }

    /// <summary>Базовая цена курса.</summary>
    decimal GetPrice();
}
