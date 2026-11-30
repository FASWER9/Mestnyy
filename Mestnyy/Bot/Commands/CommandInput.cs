namespace Mestnyy.Bot.Commands;

internal static class CommandInput
{
    public static string FirstWord(string input) =>
        input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault()?.ToLowerInvariant() ?? "";
    public static bool TryGetNumber(string input, int max, out int number)
    {
        number = 0;
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length >= 2
            && int.TryParse(parts[1], out number)
            && number >= 1
            && number <= max;
    }
}