using MediatR;
using VMS.Application.DTOs.Integrations;

namespace VMS.Application.Features.Integrations.Queries;

public record GetWebhookSubscriptionsQuery(Guid TenantId) : IRequest<List<WebhookSubscriptionDto>>;
