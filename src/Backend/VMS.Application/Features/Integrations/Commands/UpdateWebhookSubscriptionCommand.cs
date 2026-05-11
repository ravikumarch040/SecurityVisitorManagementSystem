using MediatR;
using VMS.Application.DTOs.Integrations;
using VMS.SharedKernel;

namespace VMS.Application.Features.Integrations.Commands;

public record UpdateWebhookSubscriptionCommand(
    Guid TenantId,
    Guid SubscriptionId,
    string Url,
    List<string> Events,
    bool IsActive,
    int MaxRetries) : IRequest<Result<WebhookSubscriptionDto>>;
