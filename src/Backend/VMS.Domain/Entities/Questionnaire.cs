using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class Questionnaire : TenantEntity
{
    public Guid LocationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Questions { get; set; } = "[]";
    public bool IsActive { get; set; } = true;

    public Location Location { get; set; } = null!;
}
