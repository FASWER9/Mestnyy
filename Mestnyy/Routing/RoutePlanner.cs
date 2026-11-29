using System.Globalization;
using Mestnyy.Models;

namespace Mestnyy.Routing;

public class RoutePlanner : IRoutePlanner
{
    private const int PlacesPerDay = 3;

    public List<List<Place>> BuildRoute(List<Place> places, int days)
    {
        var needed = Math.Min(places.Count, days * PlacesPerDay);
        var selected = places.Take(needed).ToList();

        var result = new List<List<Place>>();
        for (int i = 0; i < selected.Count; i += PlacesPerDay)
        {
            var chunk = selected.Skip(i).Take(PlacesPerDay).ToList();
            result.Add(OrderByNearest(chunk));
        }
        return result;
    }

    public string BuildYandexUrl(List<Place> day)
    {
        var points = string.Join("~", day.Select(p =>
            p.Lat.ToString(CultureInfo.InvariantCulture) + "," +
            p.Lon.ToString(CultureInfo.InvariantCulture)));
        return $"https://yandex.ru/maps/?rtext={points}&rtt=pd";
    }

    private static List<Place> OrderByNearest(List<Place> day)
    {
        if (day.Count < 2)
        {
            return day;
        }

        var remaining = new List<Place>(day);
        var ordered = new List<Place> { remaining[0] };
        remaining.RemoveAt(0);

        while (remaining.Count > 0)
        {
            var last = ordered[^1];
            var next = remaining.OrderBy(p => DistanceKm(last, p)).First();
            ordered.Add(next);
            remaining.Remove(next);
        }
        return ordered;
    }

    private static double DistanceKm(Place a, Place b)
    {
        const double R = 6371;
        double dLat = ToRad(b.Lat - a.Lat);
        double dLon = ToRad(b.Lon - a.Lon);
        double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                 + Math.Cos(ToRad(a.Lat)) * Math.Cos(ToRad(b.Lat))
                 * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * R * Math.Asin(Math.Sqrt(h));
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}
