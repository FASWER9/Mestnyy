using System.Globalization;
using Mestnyy.Models;

namespace Mestnyy.Routing;

public class YandexMapLinkBuilder : IMapLinkBuilder
{
    public string BuildRouteUrl(List<Place> places)
    {
        var points = new List<string>();
        foreach (var place in places)
        {
            var lat = place.Lat.ToString(CultureInfo.InvariantCulture);
            var lon = place.Lon.ToString(CultureInfo.InvariantCulture);
            points.Add(lat + "," + lon);
        }

        return "https://yandex.ru/maps/?rtext=" + string.Join("~", points) + "&rtt=pd";
    }
}
