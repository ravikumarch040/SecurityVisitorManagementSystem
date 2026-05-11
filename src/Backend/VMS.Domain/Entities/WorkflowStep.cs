using VMS.Domain.Enums;
using VMS.SharedKernel;

namespace VMS.Domain.Entities;

public class WorkflowStep : TenantEntity
{
    public Guid VisitorTypeId { get; set; }
    public WorkflowStepType StepType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsRequired { get; set; } = true;
    public string? Configuration { get; set; }

    public VisitorType VisitorType { get; set; } = null!;
}
