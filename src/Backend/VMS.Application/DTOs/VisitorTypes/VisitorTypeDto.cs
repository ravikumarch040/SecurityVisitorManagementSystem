namespace VMS.Application.DTOs.VisitorTypes;

public record VisitorTypeDto(
    Guid Id,
    Guid LocationId,
    string Name,
    string? Description,
    bool IsActive,
    int SortOrder,
    int WorkflowStepCount,
    int CustomFieldCount);
