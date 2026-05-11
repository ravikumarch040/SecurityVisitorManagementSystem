namespace VMS.Application.DTOs.VisitorTypes;

public record CreateVisitorTypeRequest(
    string Name,
    string? Description,
    int SortOrder);
