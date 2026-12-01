using Mestnyy.Models;

namespace Mestnyy.Places;

public static class PlaceMerger
{
    public static List<Place> Interleave(IReadOnlyList<List<Place>> groups)
    {
        var result = new List<Place>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var longest = 0;
        foreach (var group in groups)
        {
            longest = Math.Max(longest, group.Count);
        }

        for (int i = 0; i < longest; i++)
        {
            foreach (var group in groups)
            {
                if (i < group.Count && seen.Add(group[i].Name + "|" + group[i].Address))
                {
                    result.Add(group[i]);
                }
            }
        }

        return result;
    }
}
