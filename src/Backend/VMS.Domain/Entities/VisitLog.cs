using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class VisitLog : TenantEntity
{
    public Guid VisitId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public Visit Visit { get; set; } = null!;
}
