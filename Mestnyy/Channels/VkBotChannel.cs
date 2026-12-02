using Mestnyy.Bot;
using Mestnyy.Logging;
using VkNet.Abstractions;
using VkNet.Exception;
using VkNet.Model;

namespace Mestnyy.Channels;

public class VkBotChannel : IBotChannel
{
    private const int WaitSeconds = 25;
    private const int MaxMessageLength = 4000;
    private static readonly TimeSpan ReconnectDelay = TimeSpan.FromSeconds(5);

    private readonly IVkApi _api;
    private readonly ulong _groupId;
    private readonly MestnyyBot _bot;
    private readonly IAppLogger _logger;

    public VkBotChannel(IVkApi api, ulong groupId, MestnyyBot bot, IAppLogger logger)
    {
        _api = api;
        _groupId = groupId;
        _bot = bot;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken token)
    {
        LongPollServerResponse? server = null;
        ulong ts = 0;

        while (!token.IsCancellationRequested)
        {
            try
            {
                if (server == null)
                {
                    server = await _api.Groups.GetLongPollServerAsync(_groupId, token);
                    ts = server.Ts;
                    _logger.Info("Подключился к Long Poll сообщества, жду сообщений.");
                }

                var history = await _api.Groups.GetBotsLongPollHistoryAsync(new BotsLongPollHistoryParams
                {
                    Server = server.Server,
                    Key = server.Key,
                    Ts = ts,
                    Wait = WaitSeconds
                }, token);

                ts = history.Ts;
                if (history.Updates == null)
                {
                    continue;
                }

                foreach (var update in history.Updates)
                {
                    await HandleUpdateAsync(update, token);
                }
            }
            catch (LongPollOutdateException ex)
            {
                ts = ex.Ts;
            }
            catch (LongPollException)
            {
                _logger.Info("Ключ Long Poll устарел, получаю новый.");
                server = null;
            }
            catch (Exception ex)
            {
                if (token.IsCancellationRequested)
                {
                    break;
                }

                _logger.Error("Ошибка Long Poll, переподключаюсь через 5 секунд.", ex);
                server = null;
                await Task.Delay(ReconnectDelay, token);
            }
        }
    }

    private async Task HandleUpdateAsync(GroupUpdate update, CancellationToken token)
    {
        var messageNew = update.Instance as MessageNew;
        if (messageNew == null || messageNew.Message == null)
        {
            return;
        }

        var message = messageNew.Message;
        if (message.FromId == null || message.PeerId == null)
        {
            return;
        }

        var userId = message.FromId.Value;
        var peerId = message.PeerId.Value;
        if (userId <= 0 || userId != peerId)
        {
            return;
        }

        var reply = await BuildReplyAsync(userId, message.Text);
        await SendAsync(peerId, reply, token);
    }

    private async Task<string> BuildReplyAsync(long userId, string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return "Я понимаю только текст. Напиши «помощь», чтобы увидеть, что я умею.";
        }

        try
        {
            return await _bot.HandleMessageAsync(userId, text);
        }
        catch (Exception ex)
        {
            _logger.Error($"Не удалось обработать сообщение пользователя {userId}.", ex);
            return "Что-то пошло не так. Попробуй ещё раз чуть позже.";
        }
    }

    private async Task SendAsync(long peerId, string text, CancellationToken token)
    {
        var parts = MessageSplitter.Split(text, MaxMessageLength);
        foreach (var part in parts)
        {
            try
            {
                await _api.Messages.SendAsync(new MessagesSendParams
                {
                    PeerId = peerId,
                    Message = part,
                    RandomId = Random.Shared.Next(1, int.MaxValue)
                }, token);
            }
            catch (Exception ex)
            {
                _logger.Error($"Не удалось отправить сообщение в диалог {peerId}.", ex);
                return;
            }
        }
    }
}
