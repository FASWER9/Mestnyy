using System.Text;
using Mestnyy.Bot;
using Mestnyy.Bot.Commands;
using Mestnyy.Bot.Formatting;
using Mestnyy.Channels;
using Mestnyy.Config;
using Mestnyy.Favorites;
using Mestnyy.Logging;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;
using VkNet;
using VkNet.Model;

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
    var deepSeek = new DeepSeekParser(httpClient, settings.DeepSeekApiKey, logger);
    parser = new FallbackQueryParser(deepSeek, new KeywordQueryParser());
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

IBotChannel channel;
if (string.IsNullOrWhiteSpace(settings.VkAccessToken) || settings.VkGroupId == 0)
{
    logger.Info("VK_ACCESS_TOKEN или VK_GROUP_ID не заданы, запускаю консольный режим.");
    channel = new ConsoleChannel(bot);
}
else
{
    var vkApi = new VkApi();
    await vkApi.AuthorizeAsync(new ApiAuthParams { AccessToken = settings.VkAccessToken });
    channel = new VkBotChannel(vkApi, (ulong)settings.VkGroupId, bot, logger);
    logger.Info("Бот запущен в VK. Для остановки нажми Ctrl+C.");
}

using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    stop.Cancel();
};

try
{
    await channel.RunAsync(stop.Token);
}
catch (OperationCanceledException)
{
}

logger.Info("Бот остановлен.");
