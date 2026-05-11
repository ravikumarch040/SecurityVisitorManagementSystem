using VMS.Domain.Enums;

namespace VMS.Application.DTOs.VisitorTypes;

public record CreateWorkflowStepRequest(
    WorkflowStepType StepType,
    string Name,
    string? Description,
    int SortOrder,
    bool IsRequired,
    string? Configuration);
