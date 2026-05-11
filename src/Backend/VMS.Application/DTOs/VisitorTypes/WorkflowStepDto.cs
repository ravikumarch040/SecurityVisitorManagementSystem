using VMS.Domain.Enums;

namespace VMS.Application.DTOs.VisitorTypes;

public record WorkflowStepDto(
    Guid Id,
    WorkflowStepType StepType,
    string Name,
    string? Description,
    int SortOrder,
    bool IsRequired,
    string? Configuration);
