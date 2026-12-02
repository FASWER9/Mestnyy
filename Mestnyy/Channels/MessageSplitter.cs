using System.Text;

namespace Mestnyy.Channels;

public static class MessageSplitter
{
    public static List<string> Split(string text, int maxLength)
    {
        var parts = new List<string>();
        var current = new StringBuilder();
        var lines = text.Split('\n');

        foreach (var line in lines)
        {
            if (current.Length > 0 && current.Length + line.Length + 1 > maxLength)
            {
                AddPart(parts, current.ToString());
                current.Clear();
            }

            if (line.Length > maxLength)
            {
                AddLongLine(parts, line, maxLength);
                continue;
            }

            current.Append(line);
            current.Append('\n');
        }

        AddPart(parts, current.ToString());
        return parts;
    }

    private static void AddLongLine(List<string> parts, string line, int maxLength)
    {
        var start = 0;
        while (start < line.Length)
        {
            var length = Math.Min(maxLength, line.Length - start);
            AddPart(parts, line.Substring(start, length));
            start += length;
        }
    }

    private static void AddPart(List<string> parts, string part)
    {
        var trimmed = part.TrimEnd();
        if (trimmed.Length > 0)
        {
            parts.Add(trimmed);
        }
    }
}
