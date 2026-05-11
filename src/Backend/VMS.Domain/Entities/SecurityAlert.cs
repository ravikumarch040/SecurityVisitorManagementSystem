using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class SecurityAlert : TenantEntity
{
    public Guid? LocationId { get; set; }
    public Guid? VisitId { get; set; }
    public Guid? WatchlistEntryId { get; set; }
    public AlertType AlertType { get; set; }
    public AlertSeverity Severity { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public bool IsResolved { get; set; }
    public string? ResolvedBy { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolutionNotes { get; set; }

    public Location? Location { get; set; }
    public Visit? Visit { get; set; }
    public WatchlistEntry? WatchlistEntry { get; set; }
}
