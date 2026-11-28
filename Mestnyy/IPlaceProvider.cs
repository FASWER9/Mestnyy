namespace Mestnyy;

public interface IPlaceProvider
{
    Task<List<Place>> GetPlacesAsync(string city);

    IEnumerable<string> KnownCities { get; }
}
