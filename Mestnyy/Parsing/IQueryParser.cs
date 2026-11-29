using Mestnyy.Models;

namespace Mestnyy.Parsing;

public interface IQueryParser
{
    Task<ParsedQuery?> ParseAsync(string text);
}
