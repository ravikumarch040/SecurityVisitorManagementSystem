using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.SharedKernel;

namespace VMS.Application.Features.Integrations.Commands;

public class DeleteWebhookSubscriptionCommandHandler : IRequestHandler<DeleteWebhookSubscriptionCommand, Result>
{
    private readonly IAppDbContext _context;

    public DeleteWebhookSubscriptionCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _context.WebhookSubscriptions
            .FirstOrDefaultAsync(s => s.Id == request.SubscriptionId && s.TenantId == request.TenantId, cancellationToken);

        if (subscription == null)
            return Result.Failure("Webhook subscription not found.");

        _context.WebhookSubscriptions.Remove(subscription);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
