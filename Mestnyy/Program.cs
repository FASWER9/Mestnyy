using System.Text;
using Mestnyy.Bot;
using Mestnyy.Favorites;
using Mestnyy.Parsing;
using Mestnyy.Places;
using Mestnyy.Routing;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

IQueryParser parser;
var deepSeek = DeepSeekParser.TryCreate();
if (deepSeek != null)
{
    parser = new FallbackQueryParser(deepSeek, new KeywordQueryParser());
}
else
{
    parser = new KeywordQueryParser();
}

var bot = new MestnyyBot(
    parser,
    new StaticPlaceCatalog(),
    new RoutePlanner(),
    new FavoritesStore());

Console.WriteLine(MestnyyBot.HelpText);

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
