using Mestnyy.Logging;
using Mestnyy.Models;

namespace Mestnyy.Places;

public class FallbackPlaceProvider : IPlaceProvider
{
    private readonly IPlaceProvider _primary;
    private readonly IPlaceProvider _fallback;
    private readonly IAppLogger _logger;

    public FallbackPlaceProvider(IPlaceProvider primary, IPlaceProvider fallback, IAppLogger logger)
    {
        _primary = primary;
        _fallback = fallback;
        _logger = logger;
    }

    public async Task<List<Place>> GetPlacesAsync(string city, IReadOnlyList<string> interests)
    {
        try
        {
            var places = await _primary.GetPlacesAsync(city, interests);
            if (places.Count > 0)
            {
                return places;
            }

            _logger.Info($"Основной источник ничего не нашёл по «{city}», беру запасной каталог.");
        }
        catch (Exception ex)
        {
            _logger.Error("Основной источник мест недоступен, беру запасной каталог.", ex);
        }

        return await _fallback.GetPlacesAsync(city, interests);
    }
}
