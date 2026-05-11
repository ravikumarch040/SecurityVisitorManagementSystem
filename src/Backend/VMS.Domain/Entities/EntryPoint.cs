using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class EntryPoint : TenantEntity
{
    public Guid LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public Location Location { get; set; } = null!;
}
