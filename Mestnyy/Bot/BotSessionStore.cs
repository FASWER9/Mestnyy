namespace Mestnyy.Bot;

public class BotSessionStore
{
    private readonly Dictionary<long, BotSession> _sessions = new();

    public BotSession GetOrCreate(long userId)
    {
        if (!_sessions.TryGetValue(userId, out var session))
        {
            session = new BotSession(userId);
            _sessions[userId] = session;
        }

        return session;
    }
}
