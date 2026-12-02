using Mestnyy.Bot;
using Mestnyy.Bot.Commands;

namespace Mestnyy.Channels;

public class ConsoleChannel : IBotChannel
{
    private const long ConsoleUserId = 0;

    private readonly MestnyyBot _bot;

    public ConsoleChannel(MestnyyBot bot)
    {
        _bot = bot;
    }

    public async Task RunAsync(CancellationToken token)
    {
        Console.WriteLine(HelpCommand.Text);
        Console.WriteLine("Консольный режим. Для выхода напиши «выход».");

        while (!token.IsCancellationRequested)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nты > ");
            Console.ResetColor();

            var input = Console.ReadLine();
            if (input == null)
            {
                break;
            }

            input = input.Trim();
            if (input.Length == 0)
            {
                continue;
            }

            if (IsExitCommand(input))
            {
                break;
            }

            Console.WriteLine("Подбираю места…");
            try
            {
                var reply = await _bot.HandleMessageAsync(ConsoleUserId, input);
                Console.WriteLine(reply);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Что-то пошло не так: " + ex.Message);
            }
        }

        Console.WriteLine("Пока! Возвращайся.");
    }

    private static bool IsExitCommand(string input)
    {
        var lower = input.ToLowerInvariant();
        return lower == "выход" || lower == "exit" || lower == "quit";
    }
}
