using Mestnyy.Models;

namespace Mestnyy.Bot;

public class BotSession(long userId)
{
    private readonly List<Place> _lastShown = [];

    public long UserId { get; } = userId;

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
