using System.Text;
using Mestnyy.Models;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;

namespace Mestnyy.Bot.Commands;

public class SearchCommand : IBotCommand
{
    private readonly IQueryParser _parser;
    private readonly IPlaceProvider _places;
    private readonly IRoutePlanner _routePlanner;

    public SearchCommand(IQueryParser parser, IPlaceProvider places, IRoutePlanner routePlanner)
    {
        _parser = parser;
        _places = places;
        _routePlanner = routePlanner;
    }

    public bool CanHandle(string input)
    {
        return true;
    }

    public async Task<string> ExecuteAsync(string input, BotSession session)
    {
        var query = await _parser.ParseAsync(input)
            ?? new ParsedQuery(null, 1, new List<string>());

        var city = query.City ?? session.CurrentCity;
        if (city == null)
        {
            return "А в каком городе? Напиши, например: «Саратов» или «на 2 дня в Казани».";
        }

        var all = await _places.GetPlacesAsync(city);
        if (all.Count == 0)
        {
            var known = string.Join(", ", _places.KnownCities);
            return $"Про «{city}» у меня пока нет данных. Знаю города: {known}.";
        }
        session.RememberCity(city);

        var matched = FilterByInterests(all, query.Interests);
        if (matched.Count == 0)
        {
            return "Под такой запрос в этом городе у меня ничего нет. " +
                   "Попробуй соседнюю категорию — например, «природа» или «еда».";
        }

        var route = _routePlanner.BuildRoute(matched, query.Days);
        session.RememberShown(route);
        return FormatRoute(city, route);
    }

    private static List<Place> FilterByInterests(List<Place> places, List<string> interests)
    {
        if (interests.Count == 0)
        {
            return new List<Place>(places);
        }

        var result = new List<Place>();
        foreach (var place in places)
        {
            if (interests.Contains(place.Category))
            {
                result.Add(place);
            }
        }
        return result;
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
}
