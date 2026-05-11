using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class VisitorType : TenantEntity
{
    public Guid LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public Location Location { get; set; } = null!;
    public ICollection<WorkflowStep> WorkflowSteps { get; set; } = new List<WorkflowStep>();
    public ICollection<CustomField> CustomFields { get; set; } = new List<CustomField>();
}
