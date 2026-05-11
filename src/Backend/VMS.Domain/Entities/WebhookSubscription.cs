using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class WebhookSubscription : TenantEntity
{
    public string Url { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public string Events { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
    public int MaxRetries { get; set; } = 3;
    public DateTime? LastTriggered { get; set; }
}
