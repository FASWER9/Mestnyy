using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Places;

public static class PlaceTopics
{
    public static List<string> Resolve(IReadOnlyList<string> interests)
    {
        var topics = new List<string>();
        foreach (var interest in interests)
        {
            if (!topics.Contains(interest))
            {
                topics.Add(interest);
            }
        }

        if (topics.Count == 0)
        {
            topics.Add(Categories.Sights);
        }

        return topics;
    }

    public static async Task<List<Place>> SearchAllAsync(List<string> topics,
        Func<string, Task<List<Place>>> searchTopic)
    {
        var tasks = new List<Task<List<Place>>>();
        foreach (var topic in topics)
        {
            tasks.Add(searchTopic(topic));
        }

        var groups = await Task.WhenAll(tasks);
        return PlaceMerger.Interleave(groups);
    }
}
