using System.Collections.Concurrent;
using System.Text.Json;
using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Places;

public class DgisPlaceProvider : IPlaceProvider
{
    private const string ApiUrl = "https://catalog.api.2gis.com/3.0/items";
    private const int PlacesPerCategory = 8;
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromHours(24);

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly string _apiKey;
    private readonly ConcurrentDictionary<string, CachedCity> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public DgisPlaceProvider(string apiKey)
    {
        _apiKey = apiKey;
    }

   public IEnumerable<string> KnownCities => Array.Empty<string>();

    public async Task<List<Place>> GetPlacesAsync(string city)
    {
        var canonical = Cities.Find(city) ?? city.Trim();

        if (_cache.TryGetValue(canonical, out var cached)
            && DateTime.UtcNow - cached.LoadedAt < CacheLifetime)
        {
            return new List<Place>(cached.Places);
        }

        var places = await LoadCityAsync(canonical);
        if (places.Count > 0)
        {
            _cache[canonical] = new CachedCity(DateTime.UtcNow, places);
        }
        return new List<Place>(places);
    }

    private async Task<List<Place>> LoadCityAsync(string city)
    {
        var tasks = new List<Task<List<Place>>>();
        foreach (var category in Categories.Names)
        {
            tasks.Add(SearchCategoryAsync(city, category));
        }

        var perCategory = await Task.WhenAll(tasks);
        return Interleave(perCategory);
    }

    private async Task<List<Place>> SearchCategoryAsync(string city, string category)
    {
        var result = new List<Place>();
        var query = Categories.SearchQuery(category);
        if (query == null)
        {
            return result;
        }

        var url = $"{ApiUrl}?q={Uri.EscapeDataString($"{query} {city}")}" +
                  "&type=branch&page_size=10&locale=ru_RU" +
                  "&fields=items.point,items.rubrics" +
                  $"&key={Uri.EscapeDataString(_apiKey)}";

        try
        {
            using var response = await _http.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var code = root.GetProperty("meta").GetProperty("code").GetInt32();
            if (code == 404)
            {
                return result;
            }
            if (code != 200)
            {
                Console.Error.WriteLine($"[2GIS] «{query} {city}»: код {code}, ответ: {Shorten(json)}");
                return result;
            }

            foreach (var item in root.GetProperty("result").GetProperty("items").EnumerateArray())
            {
                if (HasExcludedRubric(item))
                {
                    continue;
                }
                var place = ParsePlace(item, category);
                if (place != null)
                {
                    result.Add(place);
                }
                if (result.Count >= PlacesPerCategory)
                {
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[2GIS] «{query} {city}»: {ex.Message}");
        }

        return result;
    }

    private static Place? ParsePlace(JsonElement item, string category)
    {
        if (!item.TryGetProperty("name", out var nameElement)
            || !item.TryGetProperty("point", out var point)
            || !point.TryGetProperty("lat", out var lat)
            || !point.TryGetProperty("lon", out var lon))
        {
            return null;
        }

        var name = nameElement.GetString();
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var address = "";
        if (item.TryGetProperty("address_name", out var addressElement))
        {
            address = addressElement.GetString() ?? "";
        }

        return new Place(name, category, ReadDescription(item, category),
            address, lat.GetDouble(), lon.GetDouble());
    }

    private static readonly string[] ExcludedRubrics =
    ["гостиниц", "отел", "хостел", "парковк", "автостоянк"];

    private static bool HasExcludedRubric(JsonElement item)
    {
        if (!item.TryGetProperty("rubrics", out var rubrics))
        {
            return false;
        }

        foreach (var rubric in rubrics.EnumerateArray())
        {
            if (!rubric.TryGetProperty("name", out var nameElement))
            {
                continue;
            }

            var name = nameElement.GetString()?.ToLowerInvariant() ?? "";
            foreach (var banned in ExcludedRubrics)
            {
                if (name.Contains(banned))
                {
                    return true;
                }
            }
        }
        return false;
    }
    private static string ReadDescription(JsonElement item, string fallback)
    {
        if (!item.TryGetProperty("rubrics", out var rubrics))
        {
            return fallback;
        }

        var names = new List<string>();
        foreach (var rubric in rubrics.EnumerateArray())
        {
            if (rubric.TryGetProperty("name", out var name) && name.GetString() is { Length: > 0 } text)
            {
                names.Add(text);
            }
            if (names.Count == 2)
            {
                break;
            }
        }

        return names.Count > 0 ? string.Join(", ", names) : fallback;
    }

    private static List<Place> Interleave(List<Place>[] groups)
    {
        var result = new List<Place>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < PlacesPerCategory; i++)
        {
            foreach (var group in groups)
            {
                if (i < group.Count && seen.Add(group[i].Name + "|" + group[i].Address))
                {
                    result.Add(group[i]);
                }
            }
        }
        return result;
    }

    private static string Shorten(string text)
    {
        return text.Length <= 200 ? text : text[..200] + "…";
    }

    private record CachedCity(DateTime LoadedAt, List<Place> Places);
}