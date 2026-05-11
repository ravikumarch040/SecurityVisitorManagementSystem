using MediatR;
using VMS.Application.Common.Interfaces;
using VMS.Application.DTOs.Notifications;
using VMS.Domain.Entities;
using VMS.SharedKernel;

namespace VMS.Application.Features.Notifications.Commands;

public class CreateNotificationTemplateCommandHandler : IRequestHandler<CreateNotificationTemplateCommand, Result<NotificationTemplateDto>>
{
    private readonly IAppDbContext _context;

    public CreateNotificationTemplateCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<NotificationTemplateDto>> Handle(CreateNotificationTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = new NotificationTemplate
        {
            TenantId = request.TenantId,
            LocationId = request.LocationId,
            Name = request.Name,
            Subject = request.Subject,
            Body = request.Body,
            Channel = request.Channel,
            EventTrigger = request.EventTrigger
        };

        _context.NotificationTemplates.Add(template);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new NotificationTemplateDto(
            template.Id, template.Name, template.Subject, template.Body,
            template.Channel, template.EventTrigger, template.IsActive));
    }
}
