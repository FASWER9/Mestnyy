using System.Text;
using Mestnyy.Favorites;

namespace Mestnyy.Bot.Commands;

public class FavoritesCommand : IBotCommand
{
    private readonly IFavoritesStore _favorites;

    public FavoritesCommand(IFavoritesStore favorites)
    {
        _favorites = favorites;
    }

    public bool CanHandle(string input)
    {
        return CommandInput.FirstWord(input) == "избранное";
    }

    public Task<string> ExecuteAsync(string input, BotSession session)
    {
        var all = _favorites.All;
        if (all.Count == 0)
        {
            return Task.FromResult(
                "В избранном пока пусто. Спроси что-нибудь про город и сохрани место.");
        }

        var sb = new StringBuilder();
        sb.AppendLine("Твоё избранное:");
        for (int i = 0; i < all.Count; i++)
        {
            sb.AppendLine($"  {i + 1}. {all[i].Name} — {all[i].Address}");
        }
        sb.Append("Чтобы убрать место, напиши «удалить N».");
        return Task.FromResult(sb.ToString());
    }
}
