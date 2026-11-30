using Mestnyy.Favorites;

namespace Mestnyy.Bot.Commands;

public class SaveCommand : IBotCommand
{
    private readonly IFavoritesStore _favorites;

    public SaveCommand(IFavoritesStore favorites)
    {
        _favorites = favorites;
    }

    public bool CanHandle(string input)
    {
        return CommandInput.FirstWord(input) == "сохранить";
    }

    public Task<string> ExecuteAsync(string input, BotSession session)
    {
        if (!CommandInput.TryGetNumber(input, session.LastShown.Count, out var number))
        {
            return Task.FromResult(
                "Напиши так: «сохранить 2» — номер места из последней подборки.");
        }

        var place = session.LastShown[number - 1];
        if (_favorites.Add(place))
        {
            return Task.FromResult($"Готово, «{place.Name}» в избранном.");
        }

        return Task.FromResult("Это место уже в избранном.");
    }
}
