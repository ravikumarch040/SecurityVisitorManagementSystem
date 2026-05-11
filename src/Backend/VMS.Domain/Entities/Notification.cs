using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Notification : TenantEntity
{
    public string RecipientUserId { get; set; } = string.Empty;
    public Guid? VisitId { get; set; }
    public NotificationChannel Channel { get; set; }
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime? SentAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public int RetryCount { get; set; }
    public string? ErrorMessage { get; set; }

    public AppUser? Recipient { get; set; }
    public Visit? Visit { get; set; }
}
