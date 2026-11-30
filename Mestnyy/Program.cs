using System.Text;
using Mestnyy.Bot;
using Mestnyy.Config;
using Mestnyy.Favorites;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;
using Mestnyy.Bot.Commands;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var envFilePath = DotEnvReader.FindFile(AppContext.BaseDirectory, ".env");

AppSettings settings;
try
{
    settings = new AppSettingsLoader(envFilePath).Load();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
    return;
}

IQueryParser parser;
if (string.IsNullOrWhiteSpace(settings.DeepSeekApiKey))
{
    parser = new KeywordQueryParser();
}
else
{
    parser = new FallbackQueryParser(new DeepSeekParser(settings.DeepSeekApiKey), new KeywordQueryParser());
}

var favorites = new FavoritesStore();

var bot = new MestnyyBot(
[
    new HelpCommand(),
    new FavoritesCommand(favorites),
    new SaveCommand(favorites),
    new RemoveCommand(favorites),
    new SearchCommand(parser, new StaticPlaceCatalog(), new RoutePlanner()), // последняя: ловит всё остальное
]);

Console.WriteLine(HelpCommand.Text);

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("\nты > ");
    Console.ResetColor();

    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(input))
    {
        continue;
    }

    if (input.ToLower() is "выход" or "exit" or "quit")
    {
        break;
    }

    Console.WriteLine("Подбираю места…");
    var reply = await bot.HandleMessageAsync(input);
    Console.WriteLine(reply);
}

Console.WriteLine("Пока! Возвращайся.");
