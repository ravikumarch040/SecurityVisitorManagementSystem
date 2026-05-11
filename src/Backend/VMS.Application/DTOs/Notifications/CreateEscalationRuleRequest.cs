namespace VMS.Application.DTOs.Notifications;

public record CreateEscalationRuleRequest(
    string Name, int EscalationDelayMinutes, string? BackupHostUserId,
    bool NotifySecurity, bool NotifyReception);
