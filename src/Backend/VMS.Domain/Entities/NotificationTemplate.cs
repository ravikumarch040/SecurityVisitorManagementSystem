using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class NotificationTemplate : TenantEntity
{
    public Guid? LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public NotificationChannel Channel { get; set; }
    public string? EventTrigger { get; set; }
    public bool IsActive { get; set; } = true;

    public Location? Location { get; set; }
}
