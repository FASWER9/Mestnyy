namespace Mestnyy.Config;

public class AppSettingsLoader(string? envFilePath)
{
    private const string DefaultDatabasePath = "mestnyy.db";

    private readonly string? _envFilePath = envFilePath;

    public AppSettings Load()
    {
        var fileValues = new Dictionary<string, string>();
        if (_envFilePath != null)
        {
            fileValues = DotEnvReader.Read(_envFilePath);
        }

        var vkAccessToken = ReadValue(fileValues, "VK_ACCESS_TOKEN");
        var vkGroupIdText = ReadValue(fileValues, "VK_GROUP_ID");
        var dgisApiKey = ReadValue(fileValues, "DGIS_API_KEY");
        var deepSeekApiKey = ReadValue(fileValues, "DEEPSEEK_API_KEY");

        var databasePath = ReadValue(fileValues, "DATABASE_PATH");
        if (databasePath.Length == 0)
        {
            databasePath = DefaultDatabasePath;
        }

        var vkGroupId = ParseGroupId(vkGroupIdText);

        return new AppSettings(vkAccessToken, vkGroupId, dgisApiKey, deepSeekApiKey, databasePath);
    }

    private static string ReadValue(Dictionary<string, string> fileValues, string name)
    {
        var fromEnvironment = Environment.GetEnvironmentVariable(name);
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return fromEnvironment.Trim();
        }

        if (fileValues.TryGetValue(name, out var fromFile))
        {
            return fromFile;
        }

        return "";
    }

    private static long ParseGroupId(string text)
    {
        if (text.Length == 0)
        {
            return 0;
        }

        if (long.TryParse(text, out var groupId) && groupId >= 0)
        {
            return groupId;
        }

        throw new InvalidOperationException("VK_GROUP_ID должен быть положительным числом.");
    }
}
