using Mestnyy.Reference;

namespace Mestnyy.Parsing;
public static class DaysParser
{
    public const int MinDays = 1;
    public const int MaxDays = 7;

    private static readonly IReadOnlyList<string> DayPrefixes = ["дн", "ден"];
    private static readonly IReadOnlyList<string> WeekendKeywords = ["выходн"];
    private static readonly IReadOnlyList<string> WeekKeywords = ["недел"];
    private static readonly IReadOnlyList<string> NoExclusions = [];

    private static readonly Dictionary<string, int> NumberWords = new()
    {
        ["один"] = 1, ["одна"] = 1, ["одну"] = 1,
        ["два"] = 2, ["две"] = 2, ["пара"] = 2, ["пару"] = 2,
        ["три"] = 3, ["четыре"] = 4, ["пять"] = 5, ["шесть"] = 6, ["семь"] = 7,
    };

    public static int Parse(string text)
    {
        var words = ToLower(TextMatcher.SplitWords(text));

        for (int i = 0; i < words.Count; i++)
        {
            if (!IsDayWord(words[i]))
            {
                continue;
            }

          var days = NumberAt(words, i - 1) ?? NumberAfterNa(words, i);
            if (days != null)
            {
                return Math.Clamp(days.Value, MinDays, MaxDays);
            }
        }

        if (TextMatcher.HasKeyword(words, WeekendKeywords, NoExclusions))
        {
            return 2;
        }

        if (TextMatcher.HasKeyword(words, WeekKeywords, NoExclusions))
        {
            return 7;
        }

        return MinDays;
    }

    private static List<string> ToLower(List<string> words)
    {
        var result = new List<string>(words.Count);
        foreach (var word in words)
        {
            result.Add(word.ToLowerInvariant());
        }
        return result;
    }

    private static bool IsDayWord(string word)
    {
        foreach (var prefix in DayPrefixes)
        {
            if (word.StartsWith(prefix, StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    private static int? NumberAfterNa(List<string> words, int dayIndex)
    {
        if (dayIndex + 1 < words.Count && words[dayIndex + 1] == "на")
        {
            return NumberAt(words, dayIndex + 2);
        }
        return null;
    }

    private static int? NumberAt(List<string> words, int index)
    {
        if (index < 0 || index >= words.Count)
        {
            return null;
        }

        var word = words[index];
        if (int.TryParse(word, out var number))
        {
            return number;
        }

        return NumberWords.TryGetValue(word, out var fromWord) ? fromWord : null;
    }
}