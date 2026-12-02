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

    public async Task<string> ExecuteAsync(string input, BotSession session)
    {
        var all = await _favorites.GetAllAsync(session.UserId);
        if (all.Count == 0)
        {
            return "В избранном пусто, удалять нечего.";
        }

        if (!CommandInput.TryGetNumber(input, all.Count, out var number))
        {
            return "Напиши в таком варианте: «удалить 2» — номер места из списка «избранное».";
        }

        var place = all[number - 1];
        await _favorites.RemoveAsync(session.UserId, place.Name);
        return $"Убрал «{place.Name}» из избранного.";
    }
}
