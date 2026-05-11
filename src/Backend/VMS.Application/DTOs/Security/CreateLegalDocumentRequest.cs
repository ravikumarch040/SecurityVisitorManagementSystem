namespace VMS.Application.DTOs.Security;

public record CreateLegalDocumentRequest(string Title, string Content, bool RequiresSignature);
