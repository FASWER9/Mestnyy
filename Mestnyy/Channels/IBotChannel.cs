namespace Mestnyy.Channels;

public interface IBotChannel
{
    Task RunAsync(CancellationToken token);
}
