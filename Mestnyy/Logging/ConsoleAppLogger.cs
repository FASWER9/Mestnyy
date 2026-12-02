namespace Mestnyy.Logging;

public class ConsoleAppLogger : IAppLogger
{
    public void Info(string message)
    {
        Write("INFO", message);
    }

    public void Error(string message, Exception? exception = null)
    {
        var text = message;
        if (exception != null)
        {
            text = $"{message} ({exception.GetType().Name}: {exception.Message})";
        }
        Write("ERROR", text);
    }

    private static void Write(string level, string text)
    {
        Console.Error.WriteLine($"[{DateTime.Now:HH:mm:ss}] {level}: {text}");
    }
}
