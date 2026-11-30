using Mestnyy.Bot.Commands;

namespace Mestnyy.Bot;

public class MestnyyBot
{
    private readonly IReadOnlyList<IBotCommand> _commands;
    private readonly BotSession _session = new();

    public MestnyyBot(IEnumerable<IBotCommand> commands)
    {
        _commands = [.. commands];
    }

    public async Task<string> HandleMessageAsync(string input)
    {
        var text = input.Trim();
        var command = _commands.FirstOrDefault(c => c.CanHandle(text));
        if (command == null)
        {
            return "Не понял. Напиши «помощь», чтобы увидеть, что я умею.";
        }
        return await command.ExecuteAsync(text, _session);
    }
}