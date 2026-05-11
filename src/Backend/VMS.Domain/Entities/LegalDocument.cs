using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class LegalDocument : TenantEntity
{
    public Guid LocationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? FilePath { get; set; }
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public bool RequiresSignature { get; set; } = true;

    public Location Location { get; set; } = null!;
}
