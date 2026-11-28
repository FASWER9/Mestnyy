namespace Mestnyy;

public interface IQueryParser
{
    Task<ParsedQuery?> ParseAsync(string text);
}
