using Mestnyy.Bot.Formatting;
using Mestnyy.Models;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;

namespace Mestnyy.Bot.Commands;

public class SearchCommand : IBotCommand
{
    private readonly IQueryParser _parser;
    private readonly IPlaceProvider _places;
    private readonly IKnownCities _knownCities;
    private readonly IRoutePlanner _routePlanner;
    private readonly IRouteReplyFormatter _formatter;

    public SearchCommand(IQueryParser parser, IPlaceProvider places, IKnownCities knownCities,
        IRoutePlanner routePlanner, IRouteReplyFormatter formatter)
    {
        _parser = parser;
        _places = places;
        _knownCities = knownCities;
        _routePlanner = routePlanner;
        _formatter = formatter;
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

        var places = await _places.GetPlacesAsync(city, query.Interests);
        if (places.Count == 0)
        {
            return NothingFoundReply(city);
        }
        session.RememberCity(city);

        var route = _routePlanner.BuildRoute(places, query.Days);
        session.RememberShown(route);
        return _formatter.Format(city, route, query.DaysLimited);
    }

    private string NothingFoundReply(string city)
    {
        var known = string.Join(", ", _knownCities.KnownCities);
        return $"Под такой запрос в «{city}» ничего не нашёл. Попробуй другой город или другие " +
               "интересы, например «природа» или «еда». " +
               $"Города, по которым у меня есть запасные данные: {known}.";
    }
}
