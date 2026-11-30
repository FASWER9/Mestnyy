using Mestnyy.Favorites;

namespace Mestnyy.Bot.Commands;

public class SaveCommand(IFavoritesStore favorites) : IBotCommand
{
    private readonly IFavoritesStore _favorites = favorites;

    public bool CanHandle(string input) => CommandInput.FirstWord(input) == "сохранить";

    public Task<string> ExecuteAsync(string input, BotSession session)
    {
        if (!CommandInput.TryGetNumber(input, session.LastShown.Count, out var num))
        {
            return Task.FromResult(
                "Напиши так: «сохранить 2» — номер места из последней подборки.");
        }

        var place = session.LastShown[num - 1];
        var reply = _favorites.Add(place)
            ? $"Готово, «{place.Name}» в избранном."
            : "Это место уже в избранном.";
        return Task.FromResult(reply);
    }
}