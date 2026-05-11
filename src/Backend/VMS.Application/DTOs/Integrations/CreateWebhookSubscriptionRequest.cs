namespace VMS.Application.DTOs.Integrations;

public record CreateWebhookSubscriptionRequest(
    string Url,
    string Secret,
    List<string> Events,
    int MaxRetries);
