using System.Text;
using Mestnyy.Models;
using Mestnyy.Parsing;
using Mestnyy.Routing;

namespace Mestnyy.Bot.Formatting;

public class RouteReplyFormatter : IRouteReplyFormatter
{
    private readonly IMapLinkBuilder _mapLinks;

    public RouteReplyFormatter(IMapLinkBuilder mapLinks)
    {
        _mapLinks = mapLinks;
    }

    public string Format(string city, List<List<Place>> route, bool daysLimited)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{city} — отличный выбор! Вот что предлагаю:");
        if (daysLimited)
        {
            sb.AppendLine($"Маршрут я составляю максимум на {DaysParser.MaxDays} дней.");
        }
        sb.AppendLine();

        var number = 1;
        for (int day = 0; day < route.Count; day++)
        {
            sb.AppendLine($"── День {day + 1} ──");
            foreach (var place in route[day])
            {
                sb.AppendLine($"{number}. {place.Name} ({place.Category})");
                sb.AppendLine($"   {place.Description}");
                if (!string.IsNullOrWhiteSpace(place.Address))
                {
                    sb.AppendLine($"   Адрес: {place.Address}");
                }
                number++;
            }
            sb.AppendLine($"   Маршрут дня: {_mapLinks.BuildRouteUrl(route[day])}");
            sb.AppendLine();
        }

        sb.Append("Напиши «сохранить 2», чтобы добавить место №2 в избранное, " +
                  "или «избранное», чтобы посмотреть сохранённое.");
        return sb.ToString();
    }
}
