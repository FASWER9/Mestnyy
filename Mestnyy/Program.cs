using System.Text;
using Mestnyy.Bot;
using Mestnyy.Bot.Formatting;
using Mestnyy.Config;
using Mestnyy.Favorites;
using Mestnyy.Logging;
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

var logger = new ConsoleAppLogger();
using var httpClient = new HttpClient();

IQueryParser parser;
if (string.IsNullOrWhiteSpace(settings.DeepSeekApiKey))
{
    parser = new KeywordQueryParser();
}
else
{
    parser = new FallbackQueryParser(new DeepSeekParser(httpClient, settings.DeepSeekApiKey, logger), new KeywordQueryParser());
}

IFavoritesStore favorites;
try
{
    favorites = new SqliteFavoritesStore(settings.DatabasePath);
}
catch (Exception ex)
{
    Console.WriteLine($"Не удалось открыть базу данных «{settings.DatabasePath}»: {ex.Message}");
    return;
}

var commands = new List<IBotCommand>
{
    new HelpCommand(),
    new FavoritesCommand(favorites),
    new SaveCommand(favorites),
    new RemoveCommand(favorites),
};

var staticCatalog = new StaticPlaceCatalog();
IPlaceProvider places = staticCatalog;
if (!string.IsNullOrWhiteSpace(settings.DgisApiKey))
{
    var dgis = new CachedPlaceProvider(new DgisPlaceProvider(httpClient, settings.DgisApiKey));
    places = new FallbackPlaceProvider(dgis, staticCatalog, logger);
}

var routeFormatter = new RouteReplyFormatter(new YandexMapLinkBuilder());
var searchCommand = new SearchCommand(parser, places, staticCatalog, new RoutePlanner(), routeFormatter);

var bot = new MestnyyBot(commands, searchCommand, new BotSessionStore());
var consoleUserId = 0L;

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
    try
    {
        var reply = await bot.HandleMessageAsync(consoleUserId, input);
        Console.WriteLine(reply);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Что-то пошло не так: " + ex.Message);
    }
}

Console.WriteLine("Пока! Возвращайся.");
