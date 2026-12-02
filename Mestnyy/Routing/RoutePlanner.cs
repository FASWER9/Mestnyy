using Mestnyy.Models;

namespace Mestnyy.Routing;

public class RoutePlanner : IRoutePlanner
{
    private const int PlacesPerDay = 3;

    public List<List<Place>> BuildRoute(List<Place> places, int days)
    {
        var needed = Math.Min(places.Count, days * PlacesPerDay);
        var result = new List<List<Place>>();
        var currentDay = new List<Place>();

        for (int i = 0; i < needed; i++)
        {
            currentDay.Add(places[i]);
            if (currentDay.Count == PlacesPerDay)
            {
                result.Add(OrderByNearest(currentDay));
                currentDay = new List<Place>();
            }
        }

        if (currentDay.Count > 0)
        {
            result.Add(OrderByNearest(currentDay));
        }

        return result;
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
            var last = ordered[ordered.Count - 1];
            var nearest = FindNearest(last, remaining);
            ordered.Add(nearest);
            remaining.Remove(nearest);
        }

        return ordered;
    }

    private static Place FindNearest(Place from, List<Place> candidates)
    {
        var nearest = candidates[0];
        var nearestDistance = DistanceKm(from, nearest);

        for (int i = 1; i < candidates.Count; i++)
        {
            var distance = DistanceKm(from, candidates[i]);
            if (distance < nearestDistance)
            {
                nearest = candidates[i];
                nearestDistance = distance;
            }
        }

        return nearest;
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

    private static double ToRad(double deg)
    {
        return deg * Math.PI / 180;
    }
}
