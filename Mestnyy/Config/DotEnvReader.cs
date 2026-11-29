namespace Mestnyy.Config;

public static class DotEnvReader
{
    public static string? FindFile(string startDirectory, string fileName)
    {
        var directory = new DirectoryInfo(startDirectory);
        while (directory != null)
        {
            var path = Path.Combine(directory.FullName, fileName);
            if (File.Exists(path))
            {
                return path;
            }
            directory = directory.Parent;
        }
        return null;
    }

    public static Dictionary<string, string> Read(string filePath)
    {
        var values = new Dictionary<string, string>();
        var lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0 || line.StartsWith("#"))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                throw new InvalidOperationException(
                    $"Ошибка в файле {filePath}, строка {i + 1}: нужен формат ИМЯ=значение.");
            }

            var name = line.Substring(0, separatorIndex).Trim();
            var value = line.Substring(separatorIndex + 1).Trim();
            values[name] = RemoveQuotes(value);
        }

        return values;
    }

    private static string RemoveQuotes(string value)
    {
        if (value.Length >= 2 && value.StartsWith("\"") && value.EndsWith("\""))
        {
            return value.Substring(1, value.Length - 2);
        }

        if (value.Length >= 2 && value.StartsWith("'") && value.EndsWith("'"))
        {
            return value.Substring(1, value.Length - 2);
        }

        return value;
    }
}
