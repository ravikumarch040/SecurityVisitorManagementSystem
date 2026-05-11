namespace VMS.Application.DTOs.Security;

public record QuestionnaireDto(Guid Id, Guid LocationId, string Title, string? Description, string Questions, bool IsActive);
