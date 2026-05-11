using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class WatchlistEntry : TenantEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? IdNumber { get; set; }
    public string? Company { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsBlocked { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime? ExpiresAt { get; set; }
    public string? AddedBy { get; set; }
}
