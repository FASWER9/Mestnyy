using Mestnyy.Bot.Commands;

namespace Mestnyy.Bot;

public class MestnyyBot
{
    private readonly List<IBotCommand> _commands;
    private readonly IBotCommand _defaultCommand;
    private readonly BotSessionStore _sessions;

    public MestnyyBot(IEnumerable<IBotCommand> commands, IBotCommand defaultCommand, BotSessionStore sessions)
    {
        _commands = new List<IBotCommand>(commands);
        _defaultCommand = defaultCommand;
        _sessions = sessions;
    }

    public async Task<string> HandleMessageAsync(long userId, string input)
    {
        var text = input.Trim();
        var session = _sessions.GetOrCreate(userId);
        var command = FindCommand(text);
        return await command.ExecuteAsync(text, session);
    }

    private IBotCommand FindCommand(string text)
    {
        foreach (var command in _commands)
        {
            if (command.CanHandle(text))
            {
                return command;
            }
        }

        return _defaultCommand;
    }
}
