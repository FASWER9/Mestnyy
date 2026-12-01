using Mestnyy.Models;

namespace Mestnyy.Bot.Formatting;

public interface IRouteReplyFormatter
{
    string Format(string city, List<List<Place>> route, bool daysLimited);
}
