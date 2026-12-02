namespace Mestnyy.Reference;

public record Category(string Name, IReadOnlyList<string> Keywords, IReadOnlyList<string> Exclusions);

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

    public const string Sights = "достопримечательности";

    public static readonly IReadOnlyList<Category> All =
    [
        new(Nature, ["природ", "парк", "лес", "горы", "прогул"], ["парковк", "лест"]),
        new(Views, ["вид", "смотров", "закат", "красив"], ["виде", "видн", "видим"]),
        new(History, ["истори", "памятник", "кремл"], []),
        new(Museums, ["музе"], []),
        new(Architecture, ["архитект"], []),
        new(Food, ["еда", "поесть", "вкусн", "ресторан", "голод", "проголод"], []),
        new(Coffee, ["кофе"], []),
        new(Kids, ["детьми", "дети", "ребёнк", "ребенк"], []),
        new(Active, ["активн", "велосип", "спорт"], []),
        new(Evening, ["вечер", "ночн", "бар", "тусов"], ["барабан"]),
    ];

    public static IReadOnlyList<string> Names
    {
        get
        {
            var names = new List<string>();
            foreach (var category in All)
            {
                names.Add(category.Name);
            }
            return names;
        }
    }

    private static readonly Dictionary<string, string> SearchQueries = new()
    {
        [Nature] = "парк",
        [Views] = "смотровая площадка",
        [History] = "достопримечательность",
        [Museums] = "музей",
        [Architecture] = "памятник архитектуры",
        [Food] = "ресторан",
        [Coffee] = "кофейня",
        [Kids] = "детский парк",
        [Active] = "прокат велосипедов",
        [Evening] = "бар",
        [Sights] = "достопримечательности",
    };

    public static string? SearchQuery(string category)
    {
        if (SearchQueries.TryGetValue(category, out var query))
        {
            return query;
        }

        return null;
    }

    public static List<string> FindInText(string text)
    {
        var words = TextMatcher.SplitWords(text.ToLowerInvariant());
        var found = new List<string>();

        foreach (var category in All)
        {
            if (TextMatcher.HasKeyword(words, category.Keywords, category.Exclusions))
            {
                found.Add(category.Name);
            }
        }

        return found;
    }

    public static string? Resolve(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var trimmed = name.Trim();
        foreach (var category in All)
        {
            if (category.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return category.Name;
            }
        }

        return null;
    }
}
