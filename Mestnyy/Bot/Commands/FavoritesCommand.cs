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

    public async Task<string> ExecuteAsync(string input, BotSession session)
    {
        var all = await _favorites.GetAllAsync(session.UserId);
        if (all.Count == 0)
        {
            return "В избранном пока пусто. Спроси что-нибудь про город и сохрани место.";
        }

        var sb = new StringBuilder();
        sb.AppendLine("Твоё избранное:");
        for (int i = 0; i < all.Count; i++)
        {
            var line = $"  {i + 1}. {all[i].Name}";
            if (!string.IsNullOrWhiteSpace(all[i].Address))
            {
                line += $" — {all[i].Address}";
            }
            sb.AppendLine(line);
        }
        sb.Append("Чтобы убрать место, напиши «удалить N».");
        return sb.ToString();
    }
}
