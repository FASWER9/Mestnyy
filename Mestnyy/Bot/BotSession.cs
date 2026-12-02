using Mestnyy.Models;

namespace Mestnyy.Bot;

public class BotSession
{
    private readonly List<Place> _lastShown = new();

    public BotSession(long userId)
    {
        UserId = userId;
    }

    public long UserId { get; }

    public string? CurrentCity { get; private set; }

    public IReadOnlyList<Place> LastShown => _lastShown;

    public void RememberCity(string city)
    {
        CurrentCity = city;
    }

    public void RememberShown(List<List<Place>> route)
    {
        _lastShown.Clear();
        foreach (var day in route)
        {
            _lastShown.AddRange(day);
        }
    }
}
