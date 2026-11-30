using Mestnyy.Models;

namespace Mestnyy.Bot;

public class BotSession
{
    public string? CurrentCity { get; set; }

    public List<Place> LastShown { get; set; } = [];
}