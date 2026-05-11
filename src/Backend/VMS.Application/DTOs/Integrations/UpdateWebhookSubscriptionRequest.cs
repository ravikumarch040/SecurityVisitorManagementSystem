namespace VMS.Application.DTOs.Integrations;

public record UpdateWebhookSubscriptionRequest(
    string Url,
    List<string> Events,
    bool IsActive,
    int MaxRetries);
