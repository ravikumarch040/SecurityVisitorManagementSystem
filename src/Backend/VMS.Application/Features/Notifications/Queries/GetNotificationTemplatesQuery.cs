using MediatR;
using VMS.Application.DTOs.Notifications;

namespace VMS.Application.Features.Notifications.Queries;

public record GetNotificationTemplatesQuery(Guid LocationId) : IRequest<List<NotificationTemplateDto>>;
