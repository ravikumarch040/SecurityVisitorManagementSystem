using System.Text.Json;
using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Integrations;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Integrations.Commands;

public class CreateWebhookSubscriptionCommandHandler : IRequestHandler<CreateWebhookSubscriptionCommand, Result<WebhookSubscriptionDto>>
{
    private readonly IAppDbContext _context;

    public CreateWebhookSubscriptionCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WebhookSubscriptionDto>> Handle(CreateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = new WebhookSubscription
        {
            TenantId = request.TenantId,
            Url = request.Url,
            Secret = request.Secret,
            Events = JsonSerializer.Serialize(request.Events ?? new List<string>()),
            IsActive = true,
            MaxRetries = request.MaxRetries
        };

        _context.WebhookSubscriptions.Add(subscription);
        await _context.SaveChangesAsync(cancellationToken);

        var events = JsonSerializer.Deserialize<List<string>>(subscription.Events) ?? new List<string>();
        return Result.Success(new WebhookSubscriptionDto(
            subscription.Id,
            subscription.TenantId,
            subscription.Url,
            subscription.Secret,
            events,
            subscription.IsActive,
            subscription.MaxRetries,
            subscription.LastTriggered));
    }
}
