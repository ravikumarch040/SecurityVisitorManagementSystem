namespace VMS.Application.DTOs.Security;

public record WatchlistEntryDto(
    Guid Id, string FullName, string? Email, string? Phone, string? IdNumber,
    string? Company, string Reason, string? Notes, bool IsBlocked,
    bool IsActive, DateTime? ExpiresAt, DateTime CreatedAt);
