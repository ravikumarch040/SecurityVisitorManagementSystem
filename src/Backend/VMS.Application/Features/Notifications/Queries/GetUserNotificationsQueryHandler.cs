using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Notifications;

namespace VMS.Application.Features.Notifications.Queries;

public class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, List<NotificationDto>>
{
    private readonly IAppDbContext _context;

    public GetUserNotificationsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.RecipientUserId == request.UserId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(
                n.Id, n.Channel, n.Status,
                n.Subject, n.Body, n.SentAt, n.ReadAt, n.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
