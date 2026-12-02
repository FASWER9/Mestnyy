namespace Mestnyy.Bot.Commands;

public class HelpCommand : IBotCommand
{
    public const string Text =
        "Привет! Я «Местный» — подскажу, куда сходить в городе.\n" +
        "\n" +
        "Просто напиши как другу, например:\n" +
        "  «я на 3 дня в Казани, хочу природу и вкусно поесть»\n" +
        "  «что посмотреть в Саратове»\n" +
        "  «Москва, музеи и кофейни»\n" +
        "\n" +
        "Команды:\n" +
        "  сохранить N — добавить место №N из подборки в избранное\n" +
        "  избранное — показать сохранённое\n" +
        "  удалить N — убрать место №N из избранного\n" +
        "  помощь — показать это сообщение";

    public bool CanHandle(string input)
    {
        var lower = input.Trim().ToLowerInvariant();
        return lower == "помощь" || lower == "help" || lower == "начать" || lower == "start";
    }

    public Task<string> ExecuteAsync(string input, BotSession session)
    {
        return Task.FromResult(Text);
    }
}
