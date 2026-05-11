using VMS.Domain.Enums;

namespace VMS.Application.DTOs.Security;

public record SecurityAlertDto(
    Guid Id, AlertType AlertType, AlertSeverity Severity, string Title,
    string? Message, bool IsResolved, string? ResolvedBy, DateTime? ResolvedAt,
    DateTime CreatedAt);
