using MediatR;
using VMS.Application.DTOs.Integrations;
using VMS.SharedKernel;

namespace VMS.Application.Features.Integrations.Commands;

public record CreateWebhookSubscriptionCommand(
    Guid TenantId,
    string Url,
    string Secret,
    List<string> Events,
    int MaxRetries) : IRequest<Result<WebhookSubscriptionDto>>;
