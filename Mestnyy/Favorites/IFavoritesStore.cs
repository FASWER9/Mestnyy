using Mestnyy.Models;

namespace Mestnyy.Favorites;

public interface IFavoritesStore
{
    IReadOnlyList<Place> All { get; }

    bool Add(Place place);

    bool Remove(string placeName);
}
