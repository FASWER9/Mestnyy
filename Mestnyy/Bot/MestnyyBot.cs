using System.Text;
using Mestnyy.Favorites;
using Mestnyy.Models;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;

namespace Mestnyy.Bot;

public class MestnyyBot
{
    private readonly IQueryParser _parser;
    private readonly IPlaceProvider _places;
    private readonly IRoutePlanner _routePlanner;
    private readonly IFavoritesStore _favorites;

    private string? _currentCity;
    private List<Place> _lastShown = new();

    public MestnyyBot(IQueryParser parser, IPlaceProvider places,
        IRoutePlanner routePlanner, IFavoritesStore favorites)
    {
        _parser = parser;
        _places = places;
        _routePlanner = routePlanner;
        _favorites = favorites;
    }

    public const string HelpText =
        "Привет! Я «Местный» — подскажу, куда сходить в городе.\n" +
        "\n" +
        "Просто напиши как другу, например:\n" +
        "  «я на 3 дня в Казани, хочу природу и вкусно поесть»\n" +
        "  «что посмотреть в Саратове»\n" +
        "  «Москва, музеи и кофейни»\n" +
        "\n" +
        "Команды: избранное · сохранить N · помощь · выход";

    public async Task<string> HandleMessageAsync(string input)
    {
        var lower = input.Trim().ToLower();

        return lower switch
        {
            "помощь" or "help" or "начать" or "start" => HelpText,
            var s when s.StartsWith("избранное") => ShowFavorites(),
            var s when s.StartsWith("сохранить") => SaveFromLastShown(input),
            _ => await HandleQueryAsync(input),
        };
    }

    private async Task<string> HandleQueryAsync(string text)
    {
        var query = await _parser.ParseAsync(text)
            ?? new ParsedQuery(null, 1, new List<string>());
        if (query == null)
        {
            return "Не получилось разобрать запрос. Попробуй ещё раз чуть позже.";
        }
        var city = query.City ?? _currentCity;
        if (city == null)
        {
            return "А в каком городе? Напиши, например: «Саратов» или «на 2 дня в Казани».";
        }
        _currentCity = city;

        var all = await _places.GetPlacesAsync(city);
        if (all.Count == 0)
        {
            var known = string.Join(", ", _places.KnownCities.Select(Capitalize));
            return $"Про «{city}» у меня пока нет данных. Знаю города: {known}.";
        }

        List<Place> matched;
        if (query.Interests.Count > 0)
        {
            matched = all.Where(p => query.Interests.Contains(p.Category)).ToList();
        }
        else
        {
            matched = all.ToList();
        }

        if (matched.Count == 0)
        {
            return "Честно: под такой запрос в этом городе у меня ничего нет. " +
                   "Попробуй соседнюю категорию — например, «природа» или «еда».";
        }

        _lastShown = matched;
        return FormatRoute(city, _routePlanner.BuildRoute(matched, query.Days));
    }

    private string FormatRoute(string city, List<List<Place>> route)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{city} — отличный выбор! Вот что предлагаю:\n");

        var n = 1;
        for (int d = 0; d < route.Count; d++)
        {
            sb.AppendLine($"── День {d + 1} ──");
            foreach (var p in route[d])
            {
                sb.AppendLine($"{n++}. {p.Name} ({p.Category})");
                sb.AppendLine($"   {p.Description}");
                sb.AppendLine($"   Адрес: {p.Address}");
            }
            sb.AppendLine($"   Маршрут дня: {_routePlanner.BuildYandexUrl(route[d])}");
            sb.AppendLine();
        }
        sb.Append("Напиши «сохранить 2», чтобы добавить место №2 в избранное, " +
                  "или «избранное», чтобы посмотреть сохранённое.");
        return sb.ToString();
    }

    private string SaveFromLastShown(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2 || !int.TryParse(parts[1], out var num)
            || num < 1 || num > _lastShown.Count)
        {
            return "Напиши так: «сохранить 2» — номер места из последней подборки.";
        }

        var place = _lastShown[num - 1];
        if (_favorites.Add(place))
        {
            return $"Готово, «{place.Name}» в избранном.";
        }
        return "Это место уже в избранном.";
    }

    private string ShowFavorites()
    {
        if (_favorites.All.Count == 0)
        {
            return "В избранном пока пусто. Спроси что-нибудь про город и сохрани место.";
        }

        var sb = new StringBuilder();
        sb.AppendLine("Твоё избранное:");
        foreach (var p in _favorites.All)
        {
            sb.AppendLine($"  - {p.Name} — {p.Address}");
        }
        return sb.ToString().TrimEnd();
    }

    private static string Capitalize(string s)
    {
        if (s.Length == 0)
        {
            return s;
        }
        return char.ToUpper(s[0]) + s[1..];
    }
}
