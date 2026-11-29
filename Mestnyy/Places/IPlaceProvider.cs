using Mestnyy.Models;

namespace Mestnyy.Places;

public interface IPlaceProvider
{
    Task<List<Place>> GetPlacesAsync(string city);

    IEnumerable<string> KnownCities { get; }
}
