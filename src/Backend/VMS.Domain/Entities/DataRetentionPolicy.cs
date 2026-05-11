using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class DataRetentionPolicy : TenantEntity
{
    public int VisitorDataRetentionDays { get; set; } = 365;
    public int AuditLogRetentionDays { get; set; } = 730;
    public int NotificationRetentionDays { get; set; } = 90;
    public bool AutoDeleteExpiredData { get; set; } = true;
    public DateTime? LastPurgeRun { get; set; }
}
