using MediatR;
using Microsoft.EntityFrameworkCore;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Notifications;

namespace VMS.Application.Features.Notifications.Queries;

public class GetNotificationTemplatesQueryHandler : IRequestHandler<GetNotificationTemplatesQuery, List<NotificationTemplateDto>>
{
    private readonly IAppDbContext _context;

    public GetNotificationTemplatesQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotificationTemplateDto>> Handle(GetNotificationTemplatesQuery request, CancellationToken cancellationToken)
    {
        return await _context.NotificationTemplates
            .AsNoTracking()
            .Where(t => t.LocationId == request.LocationId && t.IsActive)
            .Select(t => new NotificationTemplateDto(
                t.Id, t.Name, t.Subject, t.Body,
                t.Channel, t.EventTrigger, t.IsActive))
            .ToListAsync(cancellationToken);
    }
}
