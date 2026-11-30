namespace Mestnyy.Bot.Commands;

internal static class CommandInput
{
    public static string FirstWord(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return "";
        }

        return parts[0].ToLowerInvariant();
    }

    public static bool TryGetNumber(string input, int max, out int number)
    {
        number = 0;
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            return false;
        }

        if (!int.TryParse(parts[1], out number))
        {
            return false;
        }

        return number >= 1 && number <= max;
    }
}
