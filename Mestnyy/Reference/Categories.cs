namespace Mestnyy.Reference;

public record Category(string Name, string[] Keywords);

public static class Categories
{
    public const string Nature = "природа";
    public const string Views = "виды";
    public const string History = "история";
    public const string Museums = "музеи";
    public const string Architecture = "архитектура";
    public const string Food = "еда";
    public const string Coffee = "кофейни";
    public const string Kids = "с детьми";
    public const string Active = "активный отдых";
    public const string Evening = "вечерние развлечения";

    public static readonly IReadOnlyList<Category> All =
    [
        new(Nature, ["природ", "парк", "лес", "горы", "прогул"]),
        new(Views, ["вид", "смотров", "закат", "красив"]),
        new(History, ["истори", "памятник", "кремл"]),
        new(Museums, ["музе"]),
        new(Architecture, ["архитект"]),
        new(Food, ["еда", "поесть", "вкусн", "ресторан", "есть хоч"]),
        new(Coffee, ["кофе"]),
        new(Kids, ["детьми", "дети", "ребёнк", "ребенк"]),
        new(Active, ["активн", "велосип", "спорт"]),
        new(Evening, ["вечер", "ночн", "бар", "тусов"]),
    ];

    public static IEnumerable<string> Names => All.Select(c => c.Name);
    public static IEnumerable<string> FindInText(string text)
    {
        var lower = text.ToLowerInvariant();
        return All
            .Where(c => c.Keywords.Any(k => lower.Contains(k)))
            .Select(c => c.Name);
    }

    public static string? Resolve(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var exact = All.FirstOrDefault(c =>
            c.Name.Equals(text.Trim(), StringComparison.OrdinalIgnoreCase));
        return exact?.Name ?? FindInText(text).FirstOrDefault();
    }
}