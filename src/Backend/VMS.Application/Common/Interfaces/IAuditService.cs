namespace VMS.Application.Common.Interfaces;

public interface IAuditService
{
    Task LogAsync(string action, string entityType, string? entityId = null,
        string? oldValues = null, string? newValues = null,
        CancellationToken cancellationToken = default);
}
