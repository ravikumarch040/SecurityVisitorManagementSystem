namespace VMS.Application.DTOs.Security;

public record LegalDocumentDto(Guid Id, Guid LocationId, string Title, string Content, string? FilePath, int Version, bool IsActive, bool RequiresSignature);
