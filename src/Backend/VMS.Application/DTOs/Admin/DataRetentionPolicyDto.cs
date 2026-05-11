namespace VMS.Application.DTOs.Admin;

public record DataRetentionPolicyDto(
    Guid Id,
    int VisitorDataRetentionDays,
    int AuditLogRetentionDays,
    int NotificationRetentionDays,
    bool AutoDeleteExpiredData,
    DateTime? LastPurgeRun);
