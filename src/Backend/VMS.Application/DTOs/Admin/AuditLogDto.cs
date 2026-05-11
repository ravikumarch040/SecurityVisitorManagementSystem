namespace VMS.Application.DTOs.Admin;

public record AuditLogDto(
    Guid Id,
    Guid? TenantId,
    string Action,
    string EntityType,
    string? EntityId,
    string? OldValues,
    string? NewValues,
    string? UserId,
    string? UserName,
    string? IpAddress,
    DateTime CreatedAt);
