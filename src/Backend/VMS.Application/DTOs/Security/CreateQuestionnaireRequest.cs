namespace VMS.Application.DTOs.Security;

public record CreateQuestionnaireRequest(string Title, string? Description, string Questions);
