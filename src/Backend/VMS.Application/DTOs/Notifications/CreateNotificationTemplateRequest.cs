using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Notifications;

public record CreateNotificationTemplateRequest(
    string Name, string Subject, string Body,
    NotificationChannel Channel, string? EventTrigger);
