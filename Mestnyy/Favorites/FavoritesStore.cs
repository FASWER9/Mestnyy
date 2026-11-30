using System.Text.Json;
using Mestnyy.Models;

namespace Mestnyy.Favorites;

public class FavoritesStore : IFavoritesStore
{
    private readonly string _filePath;
    private readonly List<Place> _places;

    public FavoritesStore(string filePath = "favorites.json")
    {
        _filePath = filePath;
        _places = Load();
    }

    public IReadOnlyList<Place> All => _places;

    public bool Add(Place place)
    {
        if (_places.Any(p => p.Name.Equals(place.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }
        _places.Add(place);
        Save();
        return true;
    }

    public bool Remove(string placeName)
    {
        var removed = _places.RemoveAll(p =>
            p.Name.Equals(placeName, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed)
        {
            Save();
        }
        return removed;
    }

    private List<Place> Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return new List<Place>();
            }
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Place>>(json) ?? new List<Place>();
        }
        catch
        {
            return new List<Place>();
        }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_places,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}
