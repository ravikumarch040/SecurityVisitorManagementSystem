using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class EscalationRule : TenantEntity
{
    public Guid LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int EscalationDelayMinutes { get; set; } = 5;
    public string? BackupHostUserId { get; set; }
    public bool NotifySecurity { get; set; }
    public bool NotifyReception { get; set; }
    public bool IsActive { get; set; } = true;

    public Location Location { get; set; } = null!;
}
