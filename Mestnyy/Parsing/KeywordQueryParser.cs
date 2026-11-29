using Mestnyy.Models;

namespace Mestnyy.Parsing;

public class KeywordQueryParser : IQueryParser
{
    private static readonly (string[] Keys, string Name)[] Cities =
    {
        (new[] { "нижн" }, "Нижний Новгород"),
        (new[] { "казан" }, "Казань"),
        (new[] { "саратов", "энгельс" }, "Саратов"),
        (new[] { "москв" }, "Москва"),
        (new[] { "питер", "петербург", "спб" }, "Санкт-Петербург"),
        (new[] { "сочи" }, "Сочи"),
        (new[] { "екатеринбург", "екб" }, "Екатеринбург"),
    };

    private static readonly (string[] Keys, string Category)[] Interests =
    {
        (new[] { "природ", "парк", "лес", "горы", "прогул" }, "природа"),
        (new[] { "вид", "смотров", "закат", "красив" }, "виды"),
        (new[] { "истори", "памятник", "кремл" }, "история"),
        (new[] { "музе" }, "музеи"),
        (new[] { "архитект" }, "архитектура"),
        (new[] { "еда", "поесть", "вкусн", "ресторан", "есть хоч" }, "еда"),
        (new[] { "кофе" }, "кофейни"),
        (new[] { "детьми", "дети", "ребёнк", "ребенк" }, "с детьми"),
        (new[] { "активн", "велосип", "спорт" }, "активный отдых"),
        (new[] { "вечер", "ночн", "бар", "тусов" }, "вечерние развлечения"),
    };

    public Task<ParsedQuery?> ParseAsync(string text)
    {
        var lower = text.ToLower();

        string? city = null;
        foreach (var (keys, name) in Cities)
            if (keys.Any(lower.Contains)) { city = name; break; }

        var interests = new List<string>();
        foreach (var (keys, category) in Interests)
            if (keys.Any(lower.Contains) && !interests.Contains(category))
                interests.Add(category);

        int days = 1;
        var m = System.Text.RegularExpressions.Regex.Match(lower, @"на\s+(\d+)\s+дн");
        if (m.Success)
            days = int.Parse(m.Groups[1].Value);
        else if (lower.Contains("выходн"))
            days = 2;
        else if (lower.Contains("недел"))
            days = 7;

        var result = new ParsedQuery(city, Math.Clamp(days, 1, 7), interests);
        return Task.FromResult<ParsedQuery?>(result);
    }
}
