using Mestnyy.Models;

namespace Mestnyy.Places;

public class FallbackPlaceProvider(IPlaceProvider primary, IPlaceProvider fallback) : IPlaceProvider
{
    private readonly IPlaceProvider _primary = primary;
    private readonly IPlaceProvider _fallback = fallback;

    public IEnumerable<string> KnownCities => _fallback.KnownCities;

    public async Task<List<Place>> GetPlacesAsync(string city)
    {
        var places = await _primary.GetPlacesAsync(city);
        if (places.Count > 0)
        {
            return places;
        }

        return await _fallback.GetPlacesAsync(city);
    }
}