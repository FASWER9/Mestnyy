namespace Mestnyy.Config;

public class AppSettings
{
    public AppSettings(string vkAccessToken, long vkGroupId, string dgisApiKey, string deepSeekApiKey,
        string databasePath)
    {
        VkAccessToken = vkAccessToken;
        VkGroupId = vkGroupId;
        DgisApiKey = dgisApiKey;
        DeepSeekApiKey = deepSeekApiKey;
        DatabasePath = databasePath;
    }

    public string VkAccessToken { get; }

    public long VkGroupId { get; }

    public string DgisApiKey { get; }

    public string DeepSeekApiKey { get; }

    public string DatabasePath { get; }
}
