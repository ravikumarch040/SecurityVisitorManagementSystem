namespace VMS.Application.DTOs.Integrations;

public record WebhookSubscriptionDto(
    Guid Id,
    Guid TenantId,
    string Url,
    string Secret,
    List<string> Events,
    bool IsActive,
    int MaxRetries,
    DateTime? LastTriggered);
