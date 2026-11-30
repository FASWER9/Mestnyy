using Mestnyy.Favorites;

namespace Mestnyy.Bot.Commands;

public class RemoveCommand : IBotCommand
{
    private readonly IFavoritesStore _favorites;

    public RemoveCommand(IFavoritesStore favorites)
    {
        _favorites = favorites;
    }

    public bool CanHandle(string input)
    {
        return CommandInput.FirstWord(input) == "удалить";
    }

    public Task<string> ExecuteAsync(string input, BotSession session)
    {
        var all = _favorites.All;
        if (all.Count == 0)
        {
            return Task.FromResult("В избранном пусто, удалять нечего.");
        }

        if (!CommandInput.TryGetNumber(input, all.Count, out var number))
        {
            return Task.FromResult(
                "Напиши так: «удалить 2» — номер места из списка «избранное».");
        }

        var place = all[number - 1];
        _favorites.Remove(place.Name);
        return Task.FromResult($"Убрал «{place.Name}» из избранного.");
    }
}
