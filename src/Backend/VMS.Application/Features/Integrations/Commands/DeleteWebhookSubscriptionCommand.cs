using MediatR;
using VMS.SharedKernel;

namespace VMS.Application.Features.Integrations.Commands;

public record DeleteWebhookSubscriptionCommand(Guid TenantId, Guid SubscriptionId) : IRequest<Result>;
