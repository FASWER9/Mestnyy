using System.Text.Json;
using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Places;

public class DgisPlaceProvider : IPlaceProvider
{
    private const string ApiUrl = "https://catalog.api.2gis.com/3.0/items";
    private const int PlacesPerTopic = 8;
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(15);

    private static readonly string[] ExcludedRubrics =
        { "гостиниц", "отел", "хостел", "парковк", "автостоянк" };

    private readonly HttpClient _http;
    private readonly string _apiKey;

    public DgisPlaceProvider(HttpClient http, string apiKey)
    {
        _http = http;
        _apiKey = apiKey;
    }

    public async Task<List<Place>> GetPlacesAsync(string city, IReadOnlyList<string> interests)
    {
        var canonicalCity = Cities.Find(city) ?? city.Trim();
        var topics = PlaceTopics.Resolve(interests);

        return await PlaceTopics.SearchAllAsync(topics, topic => SearchTopicAsync(canonicalCity, topic));
    }

    private async Task<List<Place>> SearchTopicAsync(string city, string category)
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

        using var timeout = new CancellationTokenSource(RequestTimeout);
        using var response = await _http.GetAsync(url, timeout.Token);
        var json = await response.Content.ReadAsStringAsync(timeout.Token);

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var code = root.GetProperty("meta").GetProperty("code").GetInt32();
        if (code == 404)
        {
            return result;
        }
        if (code != 200)
        {
            throw new InvalidOperationException($"2ГИС вернул код {code}: {Shorten(json)}");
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
            if (result.Count >= PlacesPerTopic)
            {
                break;
            }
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

        var address = ReadString(item, "address_name");
        return new Place(name, category, ReadDescription(item, category),
            address, lat.GetDouble(), lon.GetDouble());
    }

    private static string ReadDescription(JsonElement item, string fallback)
    {
        var rubrics = new List<string>();
        if (item.TryGetProperty("rubrics", out var rubricsElement))
        {
            foreach (var rubric in rubricsElement.EnumerateArray())
            {
                var name = ReadString(rubric, "name");
                if (name.Length > 0)
                {
                    rubrics.Add(name);
                }
                if (rubrics.Count == 2)
                {
                    break;
                }
            }
        }

        if (rubrics.Count > 0)
        {
            return string.Join(", ", rubrics);
        }

        var comment = ReadString(item, "address_comment");
        if (comment.Length > 0)
        {
            return comment;
        }

        return fallback;
    }

    private static bool HasExcludedRubric(JsonElement item)
    {
        if (!item.TryGetProperty("rubrics", out var rubrics))
        {
            return false;
        }

        foreach (var rubric in rubrics.EnumerateArray())
        {
            var name = ReadString(rubric, "name").ToLowerInvariant();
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

    private static string ReadString(JsonElement element, string property)
    {
        if (element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String)
        {
            return value.GetString() ?? "";
        }
        return "";
    }

    private static string Shorten(string text)
    {
        if (text.Length <= 200)
        {
            return text;
        }

        return text.Substring(0, 200) + "…";
    }
}
