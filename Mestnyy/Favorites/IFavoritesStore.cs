using Mestnyy.Models;

namespace Mestnyy.Favorites;

public interface IFavoritesStore
{
    Task<IReadOnlyList<Place>> GetAllAsync(long userId);

    Task<bool> AddAsync(long userId, Place place);

    Task<bool> RemoveAsync(long userId, string placeName);
}
