using Mestnyy.Models;

namespace Mestnyy.Parsing;

public class FallbackQueryParser : IQueryParser
{
    private readonly IQueryParser _primary;
    private readonly IQueryParser _fallback;

    public FallbackQueryParser(IQueryParser primary, IQueryParser fallback)
    {
        _primary = primary;
        _fallback = fallback;
    }

    public async Task<ParsedQuery?> ParseAsync(string text)
    {
        return await _primary.ParseAsync(text)
            ?? await _fallback.ParseAsync(text);
    }
}
