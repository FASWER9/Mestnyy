using System.Text;

namespace Mestnyy.Reference;

public static class TextMatcher
{
    public static List<string> SplitWords(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();

        foreach (var symbol in text)
        {
            if (char.IsLetterOrDigit(symbol))
            {
                current.Append(symbol);
            }
            else if (current.Length > 0)
            {
                words.Add(current.ToString());
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            words.Add(current.ToString());
        }

        return words;
    }

    public static bool HasKeyword(List<string> words, IReadOnlyList<string> keywords, IReadOnlyList<string> exclusions)
    {
        foreach (var word in words)
        {
            if (StartsWithAny(word, keywords) && !StartsWithAny(word, exclusions))
            {
                return true;
            }
        }

        return false;
    }

    private static bool StartsWithAny(string word, IReadOnlyList<string> prefixes)
    {
        foreach (var prefix in prefixes)
        {
            if (word.StartsWith(prefix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
