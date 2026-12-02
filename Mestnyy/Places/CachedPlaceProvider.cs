using System.Collections.Concurrent;
using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Places;

public class CachedPlaceProvider : IPlaceProvider
{
    private const int MaxEntries = 5000;

    private readonly IPlaceProvider _inner;
    private readonly ConcurrentDictionary<string, List<Place>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public CachedPlaceProvider(IPlaceProvider inner)
    {
        _inner = inner;
    }

    public async Task<List<Place>> GetPlacesAsync(string city, IReadOnlyList<string> interests)
    {
        var canonicalCity = Cities.Find(city) ?? city.Trim();
        var topics = PlaceTopics.Resolve(interests);

        return await PlaceTopics.SearchAllAsync(topics, topic => GetTopicAsync(canonicalCity, topic));
    }

    private async Task<List<Place>> GetTopicAsync(string city, string topic)
    {
        var key = $"{city}|{topic}";
        if (_cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var places = await _inner.GetPlacesAsync(city, new List<string> { topic });
        if (_cache.Count >= MaxEntries)
        {
            _cache.Clear();
        }
        _cache[key] = places;
        return places;
    }
}
