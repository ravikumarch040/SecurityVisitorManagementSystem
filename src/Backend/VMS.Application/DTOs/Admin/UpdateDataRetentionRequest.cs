namespace VMS.Application.DTOs.Admin;

public record UpdateDataRetentionRequest(
    int VisitorDataRetentionDays,
    int AuditLogRetentionDays,
    int NotificationRetentionDays,
    bool AutoDeleteExpiredData);
