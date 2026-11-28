namespace Mestnyy;

public interface IFavoritesStore
{
    IReadOnlyList<Place> All { get; }

    bool Add(Place place);

    bool Remove(string placeName);
}
