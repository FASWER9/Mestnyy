namespace Mestnyy.Bot.Commands;

public interface IBotCommand
{
    bool CanHandle(string input);

    Task<string> ExecuteAsync(string input, BotSession session);
}