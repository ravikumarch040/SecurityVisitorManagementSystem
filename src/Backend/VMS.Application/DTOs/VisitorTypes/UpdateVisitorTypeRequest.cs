namespace VMS.Application.DTOs.VisitorTypes;

public record UpdateVisitorTypeRequest(
    string Name,
    string? Description,
    int SortOrder,
    bool IsActive);
