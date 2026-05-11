using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Notifications;

public record NotificationTemplateDto(
    Guid Id, string Name, string Subject, string Body,
    NotificationChannel Channel, string? EventTrigger, bool IsActive);
