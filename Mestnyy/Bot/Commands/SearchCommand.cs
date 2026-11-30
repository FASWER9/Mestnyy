using System.Text;
using Mestnyy.Models;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;

namespace Mestnyy.Bot.Commands;

public class SearchCommand(IQueryParser parser, IPlaceProvider places, IRoutePlanner routePlanner) : IBotCommand
{
    private readonly IQueryParser _parser = parser;
    private readonly IPlaceProvider _places = places;
    private readonly IRoutePlanner _routePlanner = routePlanner;

    public bool CanHandle(string input) => true;

    public async Task<string> ExecuteAsync(string input, BotSession session)
    {
        var query = await _parser.ParseAsync(input)
            ?? new ParsedQuery(null, 1, []);

        var city = query.City ?? session.CurrentCity;
        if (city == null)
        {
            return "А в каком городе? Напиши, например: «Саратов» или «на 2 дня в Казани».";
        }
        session.CurrentCity = city;

        var all = await _places.GetPlacesAsync(city);
        if (all.Count == 0)
        {
            var known = string.Join(", ", _places.KnownCities);
            return $"Про «{city}» у меня пока нет данных. Знаю города: {known}.";
        }

        List<Place> matched;
        if (query.Interests.Count > 0)
        {
            matched = all.Where(p => query.Interests.Contains(p.Category)).ToList();
        }
        else
        {
            matched = [.. all];
        }

        if (matched.Count == 0)
        {
            return "Честно: под такой запрос в этом городе у меня ничего нет. " +
                   "Попробуй соседнюю категорию — например, «природа» или «еда».";
        }

        session.LastShown = matched;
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
}