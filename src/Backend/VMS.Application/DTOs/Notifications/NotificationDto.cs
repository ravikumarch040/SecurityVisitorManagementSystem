using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Notifications;

public record NotificationDto(
    Guid Id, NotificationChannel Channel, NotificationStatus Status,
    string Subject, string Body, DateTime? SentAt, DateTime? ReadAt, DateTime CreatedAt);
