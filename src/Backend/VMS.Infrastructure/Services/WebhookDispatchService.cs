using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VMS.Application.Common.Interfaces;

namespace VMS.Infrastructure.Services;

public class WebhookDispatchService : IWebhookDispatchService
{
    private readonly IAppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebhookDispatchService> _logger;

    public WebhookDispatchService(IAppDbContext context, IHttpClientFactory httpClientFactory, ILogger<WebhookDispatchService> logger)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task DispatchAsync(Guid tenantId, string eventName, object payload, CancellationToken cancellationToken = default)
    {
        var subscriptions = await _context.WebhookSubscriptions
            .Where(w => w.TenantId == tenantId && w.IsActive)
            .ToListAsync(cancellationToken);

        var jsonPayload = JsonSerializer.Serialize(new { @event = eventName, data = payload, timestamp = DateTime.UtcNow });

        foreach (var sub in subscriptions)
        {
            var events = string.IsNullOrEmpty(sub.Events)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(sub.Events) ?? new List<string>();
            if (!events.Contains(eventName) && !events.Contains("*"))
                continue;

            try
            {
                var client = _httpClientFactory.CreateClient("WebhookOutbound");
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(sub.Secret));
                var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(jsonPayload)));
                content.Headers.Add("X-Webhook-Signature", signature);

                var response = await client.PostAsync(sub.Url, content, cancellationToken);
                sub.LastTriggered = DateTime.UtcNow;

                _logger.LogInformation("Webhook dispatched to {Url} for event {Event}: {Status}", sub.Url, eventName, response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to dispatch webhook to {Url} for event {Event}", sub.Url, eventName);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
