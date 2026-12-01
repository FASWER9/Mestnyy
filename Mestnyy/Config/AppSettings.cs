namespace Mestnyy.Config;

public class AppSettings(string vkAccessToken, long vkGroupId, string dgisApiKey, string deepSeekApiKey,
    string databasePath)
{
    public string VkAccessToken { get; } = vkAccessToken;

    public long VkGroupId { get; } = vkGroupId;

    public string DgisApiKey { get; } = dgisApiKey;

    public string DeepSeekApiKey { get; } = deepSeekApiKey;

    public string DatabasePath { get; } = databasePath;
}
