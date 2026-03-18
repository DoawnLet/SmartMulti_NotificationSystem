using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Notification.Worker.Resilience;

namespace Notification.Worker.Providers;

public class FcmPushProvider : IPushProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ICircuitBreaker _circuitBreaker;
    private readonly ILogger<FcmPushProvider> _logger;

    public FcmPushProvider(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ICircuitBreaker circuitBreaker,
        ILogger<FcmPushProvider> logger
    )
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _circuitBreaker = circuitBreaker;
        _logger = logger;
    }

    public async Task<bool> SendToUserTopicAsync(
        Guid userId,
        string title,
        string content,
        CancellationToken cancellationToken
    )
    {
        var serverKey = _configuration["Providers:FCM:ServerKey"];
        if (string.IsNullOrWhiteSpace(serverKey))
        {
            _logger.LogWarning("FCM server key is missing. Skip push for user {UserId}.", userId);
            return false;
        }

        return await _circuitBreaker.ExecuteAsync(
            "fcm",
            async ct =>
            {
                var client = _httpClientFactory.CreateClient("fcm");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    "key",
                    "=" + serverKey
                );

                var payload = new
                {
                    to = $"/topics/user-{userId}",
                    priority = "high",
                    notification = new { title, body = content },
                    data = new { userId },
                };

                var json = JsonSerializer.Serialize(payload);
                using var req = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = await client.PostAsync("fcm/send", req, ct);

                if (!response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync(ct);
                    _logger.LogWarning(
                        "FCM push failed for user {UserId}. Status={StatusCode}. Body={Body}",
                        userId,
                        (int)response.StatusCode,
                        responseBody
                    );
                    return false;
                }

                return true;
            },
            cancellationToken
        );
    }
}
