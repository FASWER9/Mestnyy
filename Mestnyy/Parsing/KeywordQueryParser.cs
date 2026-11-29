using System.Text.RegularExpressions;
using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Parsing;

public class KeywordQueryParser : IQueryParser
{
    public Task<ParsedQuery?> ParseAsync(string text)
    {
        var lower = text.ToLowerInvariant();

        var city = Cities.Find(lower);
        var interests = Categories.FindInText(lower).ToList();

        int days = 1;
        var m = Regex.Match(lower, @"на\s+(\d+)\s+дн");
        if (m.Success)
            days = int.Parse(m.Groups[1].Value);
        else if (lower.Contains("выходн"))
            days = 2;
        else if (lower.Contains("недел"))
            days = 7;

        var result = new ParsedQuery(city, Math.Clamp(days, 1, 7), interests);
        return Task.FromResult<ParsedQuery?>(result);
    }
}