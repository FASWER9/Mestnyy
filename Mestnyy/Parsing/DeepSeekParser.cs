using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Mestnyy.Logging;
using Mestnyy.Models;
using Mestnyy.Reference;

namespace Mestnyy.Parsing;

public class DeepSeekParser : IQueryParser
{
    private const string ApiUrl = "https://api.deepseek.com/chat/completions";

    private static readonly string SystemPrompt =
        "Ты — парсер запросов для бота-путеводителя. Из сообщения пользователя извлеки:\n" +
        "город в России, количество дней поездки и интересы.\n" +
        "Ответь СТРОГО одним JSON-объектом без пояснений и markdown:\n" +
        "{\"city\": \"Казань\" или null, \"days\": сколько дней просит пользователь, \"interests\": [\"природа\",\"еда\"]}\n" +
        "Город пиши в именительном падеже, как на карте: «Тверь», а не «Твери».\n" +
        "Допустимые интересы: " + string.Join(", ", Categories.Names) + ".\n" +
        "Если дней нет — ставь 1. Если интересов нет — пустой массив.";

    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(30);

    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly IAppLogger _logger;

    public DeepSeekParser(HttpClient http, string apiKey, IAppLogger logger)
    {
        _http = http;
        _apiKey = apiKey;
        _logger = logger;
    }

    public async Task<ParsedQuery?> ParseAsync(string text)
    {
        try
        {
            var requestBody = new
            {
                model = "deepseek-chat",
                messages = new[]
                {
                    new { role = "system", content = SystemPrompt },
                    new { role = "user", content = text }
                },
                temperature = 0.1,
                response_format = new { type = "json_object" }
            };

            var json = JsonSerializer.Serialize(requestBody);
            using var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            using var timeout = new CancellationTokenSource(RequestTimeout);
            using var response = await _http.SendAsync(request, timeout.Token);
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (content == null)
            {
                return null;
            }

            using var parsed = JsonDocument.Parse(content);
            var root = parsed.RootElement;

            string? city = null;
            var cityElement = root.GetProperty("city");
            if (cityElement.ValueKind == JsonValueKind.String)
            {
                var rawCity = cityElement.GetString();
                if (!string.IsNullOrWhiteSpace(rawCity))
                {
                    city = Cities.Find(rawCity) ?? rawCity.Trim();
                }
            }

            int requestedDays = root.GetProperty("days").GetInt32();
            var interests = new List<string>();
            foreach (var element in root.GetProperty("interests").EnumerateArray())
            {
                var category = Categories.Resolve(element.GetString());
                if (category != null && !interests.Contains(category))
                {
                    interests.Add(category);
                }
            }

            return new ParsedQuery(city, DaysParser.Limit(requestedDays), interests,
                requestedDays > DaysParser.MaxDays);
        }
        catch (Exception ex)
        {
            _logger.Error("DeepSeek не смог разобрать запрос, включается запасной парсер.", ex);
            return null;
        }
    }
}
