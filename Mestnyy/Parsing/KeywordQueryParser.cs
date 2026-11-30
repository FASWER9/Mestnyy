using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Parsing;

public class KeywordQueryParser : IQueryParser
{
    public Task<ParsedQuery?> ParseAsync(string text)
    {
        var city = Cities.Find(text) ?? FindUnknownCity(text);
        var interests = Categories.FindInText(text);
        var days = DaysParser.Parse(text);

        var result = new ParsedQuery(city, days, interests);
        return Task.FromResult<ParsedQuery?>(result);
    }

    private static string? FindUnknownCity(string text)
    {
        var words = TextMatcher.SplitWords(text);

        for (int i = 0; i < words.Count - 1; i++)
        {
            var word = words[i].ToLowerInvariant();
            var next = words[i + 1];

            if ((word == "в" || word == "во") && char.IsUpper(next[0]))
            {
                return next;
            }
        }

        return null;
    }
}
