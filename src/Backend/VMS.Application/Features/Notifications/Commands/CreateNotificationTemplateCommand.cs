using MediatR;
using VMS.Application.DTOs.Notifications;
using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Application.Features.Notifications.Commands;

public record CreateNotificationTemplateCommand(
    Guid TenantId,
    Guid LocationId,
    string Name,
    string Subject,
    string Body,
    NotificationChannel Channel,
    string? EventTrigger) : IRequest<Result<NotificationTemplateDto>>;
