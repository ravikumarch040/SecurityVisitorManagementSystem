namespace VMS.Application.DTOs.Notifications;

public record EscalationRuleDto(
    Guid Id, Guid LocationId, string Name, int EscalationDelayMinutes,
    string? BackupHostUserId, bool NotifySecurity, bool NotifyReception, bool IsActive);
