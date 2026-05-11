using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Domain.Entities;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Notifications.Commands;

public class SendBroadcastCommandHandler : IRequestHandler<SendBroadcastCommand, Result<int>>
{
    private readonly IAppDbContext _context;

    public SendBroadcastCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(SendBroadcastCommand request, CancellationToken cancellationToken)
    {
        var hostUserIds = await _context.Visits
            .AsNoTracking()
            .Where(v => v.LocationId == request.LocationId
                        && v.Status == VisitStatus.CheckedIn
                        && v.HostUserId != null)
            .Select(v => v.HostUserId!)
            .Distinct()
            .ToListAsync(cancellationToken);

        var notifications = hostUserIds.Select(userId => new Notification
        {
            TenantId = request.TenantId,
            RecipientUserId = userId,
            Channel = NotificationChannel.InApp,
            Subject = request.Subject,
            Body = request.Body,
            Status = NotificationStatus.Pending
        }).ToList();

        _context.Notifications.AddRange(notifications);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(notifications.Count);
    }
}
