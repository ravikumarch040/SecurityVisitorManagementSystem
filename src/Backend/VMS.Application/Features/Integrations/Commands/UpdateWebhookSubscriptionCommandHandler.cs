using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Integrations;
using VMS.SharedKernel;

namespace VMS.Application.Features.Integrations.Commands;

public class UpdateWebhookSubscriptionCommandHandler : IRequestHandler<UpdateWebhookSubscriptionCommand, Result<WebhookSubscriptionDto>>
{
    private readonly IAppDbContext _context;

    public UpdateWebhookSubscriptionCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WebhookSubscriptionDto>> Handle(UpdateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _context.WebhookSubscriptions
            .FirstOrDefaultAsync(s => s.Id == request.SubscriptionId && s.TenantId == request.TenantId, cancellationToken);

        if (subscription == null)
            return Result.Failure<WebhookSubscriptionDto>("Webhook subscription not found.");

        subscription.Url = request.Url;
        subscription.Events = JsonSerializer.Serialize(request.Events ?? new List<string>());
        subscription.IsActive = request.IsActive;
        subscription.MaxRetries = request.MaxRetries;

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
