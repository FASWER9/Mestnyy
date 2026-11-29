namespace Mestnyy.Reference;

public record City(string Name, string[] Keywords);
public static class Cities
{
    public const string NizhnyNovgorod = "Нижний Новгород";
    public const string Kazan = "Казань";
    public const string Saratov = "Саратов";
    public const string Moscow = "Москва";
    public const string SaintPetersburg = "Санкт-Петербург";
    public const string Sochi = "Сочи";
    public const string Yekaterinburg = "Екатеринбург";

    public static readonly IReadOnlyList<City> All =
    [
        new(NizhnyNovgorod, ["нижн"]),
        new(Kazan, ["казан"]),
        new(Saratov, ["саратов", "энгельс"]),
        new(Moscow, ["москв"]),
        new(SaintPetersburg, ["питер", "петербург", "спб"]),
        new(Sochi, ["сочи"]),
        new(Yekaterinburg, ["екатеринбург", "екб"]),
    ];
    public static string? Find(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var lower = text.ToLowerInvariant();
        return All.FirstOrDefault(c => c.Keywords.Any(k => lower.Contains(k)))?.Name;
    }
}