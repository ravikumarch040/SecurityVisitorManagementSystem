using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Integrations;

namespace VMS.Application.Features.Integrations.Queries;

public class GetWebhookSubscriptionsQueryHandler : IRequestHandler<GetWebhookSubscriptionsQuery, List<WebhookSubscriptionDto>>
{
    private readonly IAppDbContext _context;

    public GetWebhookSubscriptionsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<WebhookSubscriptionDto>> Handle(GetWebhookSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var subscriptions = await _context.WebhookSubscriptions
            .AsNoTracking()
            .Where(s => s.TenantId == request.TenantId)
            .ToListAsync(cancellationToken);

        return subscriptions.Select(s =>
        {
            var events = string.IsNullOrEmpty(s.Events)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(s.Events) ?? new List<string>();
            return new WebhookSubscriptionDto(
                s.Id,
                s.TenantId,
                s.Url,
                s.Secret,
                events,
                s.IsActive,
                s.MaxRetries,
                s.LastTriggered);
        }).ToList();
    }
}
