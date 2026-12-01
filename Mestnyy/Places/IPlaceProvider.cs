using Mestnyy.Models;

namespace Mestnyy.Places;

public interface IPlaceProvider
{
    Task<List<Place>> GetPlacesAsync(string city, IReadOnlyList<string> interests);
}
